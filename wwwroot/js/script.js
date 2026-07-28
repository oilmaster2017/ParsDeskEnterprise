console.log('ParsDesk Enterprise - Ready');
document.addEventListener('DOMContentLoaded',function(){
    setTimeout(function(){
        var alerts=document.querySelectorAll('.alert');
        alerts.forEach(function(a){setTimeout(function(){a.remove()},3000)})
    },1000)
});
