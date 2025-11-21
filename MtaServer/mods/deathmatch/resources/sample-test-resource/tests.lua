
registerTest("SampleTest", function()
    local expected = 5
    local actual = 2 + 3
    
    Assert.equals(expected, actual, "Expected " .. expected .. " but got " .. actual)
end)

registerTest("SampleFailingTest", function()
    local expected = 5
    local actual = 2 + 2
    
    Assert.equals(expected, actual, "Expected " .. expected .. " but got " .. actual)
end)


registerTest("DestroyingElementShouldDestroyChildren", function()
    local element = createElement("foo")
    local element2 = createElement("bar")
    setElementParent(element2, element)

    destroyElement(element)

    Assert.isFalse(isElement(element2), "Child elements should be destroyed when a parent is destroyed")
end)

