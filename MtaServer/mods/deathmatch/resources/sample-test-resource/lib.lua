TestResponse = {
    PASS = "pass",
    FAIL = "fail",
    WARNING = "warning",
}

local currentTest
local tests = {}

local assertContext = {}

function registerTest(name, callback)
    tests[name] = {
        name = name,
        callback = callback,
        response = TestResponse.WARNING,
        responseContent = "",
    }  
end

function runTest(name)
    if tests[name] then
        currentTest = tests[name]
        
        assertContext = { failures = {} }

        local success, failures = xpcall(tests[name].callback, function(err)
            currentTest.response = TestResponse.FAIL
            currentTest.responseContent = "Error during test execution: " .. tostring(err) .. "\n" .. debug.traceback()
        end)

        if success then
            if (not next(assertContext.failures)) then
                currentTest.response = TestResponse.PASS
                currentTest.responseContent = ""
            else
                currentTest.response = TestResponse.FAIL
                currentTest.responseContent = table.concat(assertContext.failures, "\n")
            end
        end

        return currentTest.response, currentTest.responseContent
    else
        return TestResponse.FAIL, "Test not found: " .. name
    end
end

Assert = {}
function Assert.equals(expected, actual, message)
    if expected ~= actual then
        local failureMessage = message or ("Expected " .. tostring(expected) .. " but got " .. tostring(actual))
        table.insert(assertContext.failures, failureMessage)
    end
end

function Assert.isFalse(actual, message)
    return Assert.equals(false, actual, message)    
end

function testCommandHandler(player, commandName, ...)
    local testName = table.concat({...}, " ")

    outputServerLog(testName .. " START")

    local response, content = runTest(testName)

    outputServerLog(testName .. " RESULT " .. toJSON({
        status = response,
        test = testName,
        details = content
    }))

    outputServerLog(testName .. " FINISH")
end
addCommandHandler("run-test", testCommandHandler)

function getTestsCommandHandler()
    local testNames = {}
    for testName, _ in pairs(tests) do
        table.insert(testNames, testName)
    end

    outputServerLog("get-tests RESULT " .. toJSON({
        tests = testNames
    }))

    outputServerLog("get-tests FINISH")
end
addCommandHandler("get-tests", getTestsCommandHandler)

