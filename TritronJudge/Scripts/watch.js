
var timer;
var difference;
//console.log(start_date);
function setdata(diff) {
    difference = diff
}
var compareDate = new Date();
compareDate.setDate(compareDate.getDate() + 7); //just for this demo today + 7 days

timer = setInterval(function() {
    timeBetweenDates(difference);
}, 1000);

function end() {
    
}
function timeBetweenDates(toDate) {
    var dateEntered = toDate;
    //console.log(dateEntered);
    var now = new Date();
    //console.log(" ");
    // console.log(now.getTime());
            
            
    //var difference = dateEntered.getTime() - now.getTime();
    //console.log(difference);
    if (difference < 0) {
        clearInterval(timer);
    }
    //console.log(difference);
    if (difference == 0) {

        // Timer done
        clearInterval(timer);
        clearInterval(timer);
        location.reload();

    } else {
    
        var seconds = Math.floor(difference);
        var minutes = Math.floor(seconds / 60);
        var hours = Math.floor(minutes / 60);
        var days = Math.floor(hours / 24);

        hours %= 24;
        minutes %= 60;
        seconds %= 60;

        $("#days").text(days);
        $("#hours").text(hours);
        $("#minutes").text(minutes);
        $("#seconds").text(seconds);
        --difference;
    }
    
    
}
