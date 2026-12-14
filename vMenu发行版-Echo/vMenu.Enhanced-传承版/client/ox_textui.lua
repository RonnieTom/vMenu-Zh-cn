-- Echo911: route persistent key hints through ox_lib TextUI.
-- Custom ox_lib markup in the text string:
--   `KEY`  = key badge
--   /      = spacing between key groups
--   \n     = line break
-- C# sends JSON on vMenu:oxTextUi { action = "show"|"hide", text?, position? }.

local function hide()
    if GetResourceState('ox_lib') ~= 'started' then
        return
    end

    if lib and lib.hideTextUI then
        lib.hideTextUI()
    end
end

local function show(text, position)
    if type(text) ~= 'string' or text == '' then
        return
    end

    if GetResourceState('ox_lib') ~= 'started' then
        return
    end

    -- Real newlines for ox_lib; C# may send escaped \\n in JSON which json.decode already turns into \n.
    text = text:gsub('\\n', '\n')

    lib.showTextUI(text, {
        position = position or 'bottom-center',
    })
end

local function handle(payload)
    if type(payload) ~= 'string' or payload == '' then
        return
    end

    local data = json.decode(payload)
    if type(data) ~= 'table' then
        return
    end

    local action = data.action
    if action == 'hide' then
        hide()
        return
    end

    if action == 'show' then
        show(data.text, data.position)
    end
end

AddEventHandler('vMenu:oxTextUi', handle)
RegisterNetEvent('vMenu:oxTextUi', handle)
