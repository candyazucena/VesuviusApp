function timerInactive(dotnetHelper) {
    //console.log("Entra a timer inactive js");
    var timer;
    timer = setTimeout(logout, 15 * 60 * 1000);
    document.onmousemove = resetTimer;
    document.onkeypress = resetTimer;
    document.onclick = resetTimer;

    function resetTimer() {
        //console.log("Entra a reset timer inactive js");
        clearTimeout(timer);
        timer = setTimeout(logout, 15 * 60 * 1000);
    }

    function logout() {
        //console.log("Entra a logout js");
        dotnetHelper.invokeMethodAsync("Logout");
    }
    
}