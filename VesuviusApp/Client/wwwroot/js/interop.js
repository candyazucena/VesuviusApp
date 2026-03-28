// Interop tests
// https://www.youtube.com/watch?v=p4MD6ycpQpY
function createAlert() {
    alert("Hey this is a new alert!");
}

function createPrompt(question) {
    return prompt(question);
}

function setElementTextById(id, text) {
    document.getElementById(id).innerText = text;
}

function focusOnElement(element) {
    element.focus();
}

// Barcode generation
// bwip-js
function createBarcode(canvasElement, option) {
    try {
        console.log(JSON.stringify(option));
        // The return value is the canvas element
        let canvas = bwipjs.toCanvas(canvasElement, {
            bcid: option.barcodeType,           // Barcode type
            text: option.text,                  // Text to encode
            scaleX: option.scaleX,              // Scaling factor
            scaleY: option.scaleY,              // Scaling factor
            rotate: option.rotate,              // Rotation
            height: option.height,              // Bar height, in millimeters
            width: option.width,
            includetext: option.includeText,    // Show human-readable text
            textxalign: option.textXAlign,      // Always good to set this
            textyalign: option.textYAlign,      // Always good to set this
        });
    } catch (e) {
        // `e` may be a string or Error object
        console.log(e);
    }
}

// Printing HTML
// PaperCss
window.addClass = (size, islandscape) => {
    document.body.classList.add(size);
    if (islandscape == "true") {
        document.body.classList.add("landscape");
    }
    return true;
}

window.removeClass = (size, islandscape) => {
    document.body.classList.remove(size);
    if (islandscape == "true") {
        document.body.classList.remove("landscape");
    }
    return true;
}

window.printwindow = () => {
    setTimeout(function () {
        window.print();
        window.history.back(-1);
    }, 200);
    return true;
}

// Trigger button clicks with keys
// Execute a function when the user releases a key on the keyboard
//https://stackoverflow.com/questions/55354983/how-to-bind-on-document-events-with-blazor
//https://css-tricks.com/snippets/javascript/javascript-keycodes/
document.onkeydown = function (event) {
    event = event || window.event;
    //DotNet.invokeMethodAsync('Test.ClientSide', 'JsKeyDown', event.keyCode);

    var scanElement = document.getElementById("SCAN");
    if (scanElement) {
        if (scanElement === document.activeElement) {
            // "ENTER" key on the keyboard
            if (event.keyCode === 13) {
                // Cancel the default action, if needed
                event.preventDefault();
                // Trigger the button element with a focus and click
                var element = document.getElementById("ENTER");
                element.focus();
                element.click();
            }
            scanElement.focus();
        } else {
            // ENTER OR SPACE
            if (event.keyCode === 13 || event.keyCode === 32) {
                scanElement.focus();
            }
            // "P" key on the keyboard
            if (event.keyCode === 80) {
                // Cancel the default action, if needed
                //event.preventDefault();
                // Trigger the button element with a focus and click
                var element = document.getElementById("P");
                element.focus();
                element.click();
            }
            // "T" key on the keyboard
            if (event.keyCode === 84) {
                // Cancel the default action, if needed
                //event.preventDefault();
                // Trigger the button element with a focus and click
                var element = document.getElementById("T");
                element.focus();
                element.click();
            }
        }
    }
};

let APP_ASSEMBLY = "VesuviusApp"
let connection;
let subject;
let isStreaming = false;

async function startConnectionAsync() {
    connection = new signalR.HubConnectionBuilder()
        .withUrl("/streamHub", { /*logMessageContent: true,*/ logger: signalR.LogLevel.Information })
        .build();
    let closed = false;
    connection.onclose(function (err) {
        closed = true;
        if (isStreaming === true) {
            subject.complete();
            camera.stop();
            isStreaming = false;
        }
    });
}

async function setCameraAsync(streamName, myCanvas, asciiCanvas) {
    subject = new signalR.Subject();
    camera.init({
        width: 120,
        height: 90,
        fps: 30,
        mirror: true,
        targetCanvas: myCanvas,
        onFrame: function (canvas) {
            ascii.fromCanvas(canvas, {
                contrast: 170,
                callback: function (asciiString) {
                    asciiCanvas.innerHTML = asciiString;
                    subject.next(asciiString);
                }
            });
        },
        onSuccess: function () {
            isStreaming = true;
            console.log('setCamera ok');
        },
        onError: function (error) {
            console.log(error);
        }
    });
    await connection.send("StartStream", streamName, subject);
}

//window.exampleJsFunctions = {
//    sayHello: function (dotnetHelper) {
//        return dotnetHelper.invokeMethodAsync('SayHello')
//            .then(r => console.log(r));
//    }
//};