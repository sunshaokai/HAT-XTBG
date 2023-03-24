(function() {

    var width, height, largeHeader, canvas, ctx, points, target, animateHeader = true;

    // Main
    initHeader();
    initAnimation();
    addListeners();

    function initHeader() {
        width = window.innerWidth;//获取屏幕宽度
        height = window.innerHeight;//以及长度
        target = {x: width/2, y: height/2};//获取中心点

        console.log(target);
        largeHeader = document.getElementById('large-header');//获取图片元素
        largeHeader.style.height = height+'px';
        console.log(largeHeader.style.height);

        canvas = document.getElementById('demo-canvas');
        canvas.width = width;
        canvas.height = height;
        ctx = canvas.getContext('2d');

        // create points
        points = [];
        for(var x = 0; x < width; x = x + width/20) {
            for(var y = 0; y < height; y = y + height/20) {
                var px = x + Math.random()*width/20;
                var py = y + Math.random()*height/20;
                var p = {x: px, originX: px, y: py, originY: py };
                points.push(p);
            }
        }

        // for each point find the 5 closest points
        for(var i = 0; i < points.length; i++) {
            var closest = [];
            var p1 = points[i];
            for(var j = 0; j < points.length; j++) {
                var p2 = points[j]
                if(!(p1 == p2)) {
                    var placed = false;
                    for(var k = 0; k < 5; k++) {
                        if(!placed) {
                            if(closest[k] == undefined) {
                                closest[k] = p2;
                                placed = true;
                            }
                        }
                    }

                    for(var k = 0; k < 5; k++) {
                        if(!placed) {
                            if(getDistance(p1, p2) < getDistance(p1, closest[k])) {
                                closest[k] = p2;
                                placed = true;
                            }
                        }
                    }
                }
            }
            p1.closest = closest;
        }

        // assign a circle to each point
        for(var i in points) {
            var c = new Circle(points[i], 2+Math.random()*2, 'rgba(255,255,255,0.3)');
            points[i].circle = c;
        }
    }

    // Event handling
    function addListeners() {
//        if(!('ontouchstart' in window)) {
//            window.addEventListener('mousemove', mouseMove);
              setInterval(mouseMove1,1);
              //setInterval(mouseMove1,1);

//        }
        window.addEventListener('scroll', scrollCheck);
        window.addEventListener('resize', resize);
    }

    var x=0;
    var y=0;
    var XCount=0;
    var YCount=0;
    //目前方向
    var numberX=null;
    var numberY=null;
    var ranX=null;
    var ranY=null;
    var top1=0;
    function mouseMove1() {

        if(numberX==2&&numberY==2){
            numberX=parseInt(Math.random()*2);
            numberY=parseInt(Math.random()*2);
        }

     if(top1==0){
     numberX =0;
     numberY =1;
     top1++;
     }

     if(numberX==0){

     if(x<window.innerWidth) {
     x++;
     }else{
         numberY=2;
         numberX=1;
     }
         if(x==window.innerWidth-3){
             numberY=2;
             numberX=1;
         }

     }else if(numberX==1){
     if(x>0){
     x--;
     }else{
     numberX=0;
     }
     }else{
         if(y==window.innerHeight-1){
             if(parseInt(Math.random()*2)==0){
                 numberX=0;
             }else{
                 numberX=1;
             }
         }
         if(y==3){
             if(parseInt(Math.random()*2)==0){
                 numberX=0;
             }else{
                 numberX=1;
             }
         }
     }


     //if(y==window.innerHeight-1){
     //if(parseInt(Math.random()*2)==0){
     //numberY=true;
     //}else{
     //numberX=false;
     //}
     //}

     if(numberY==0){
     if(y<window.innerHeight) {
     y++;
     }else{
         numberX=2;
     numberY=1;
     }
         if(y==window.innerHeight-3){
             numberX=2;
             numberY=1;
         }

     }else if(numberY==1){
     if(y>0){
     y--;
     }else{
     numberY=0;
     }
     }else{
         if(x==window.innerWidth-3){
             if(parseInt(Math.random()*2)==0){
                 numberY=0;
             }else{
                 numberY=1;
             }
         }
         if(x==3){
             if(parseInt(Math.random()*2)==0){
                 numberY=0;
             }else{
                 numberY=1;
             }
         }
     }



     target.x = x;
     target.y = y;
     }
/*    function mouseMove1() {
    if(top1==0){
        numberX =true;
        numberY =false;
        top1++;
    }
        if(numberX){
            if(x<window.innerWidth) {
                x++;
            }else{
                numberX=false;
            }
        }else{
            if(x>0){
                x--;
            }else{
                numberX=true;
            }
        }

        if(y==window.innerHeight-1){
            if(parseInt(Math.random()*2)==0){
                numberY=true;
            }else{
                numberX=false;
            }
        }

        if(numberY){
            if(y<window.innerHeight) {
                y++;
            }else{
                numberY=false;
            }
        }else{
            if(y>0){
                y--;
            }else{
                numberY=true;
            }
        }

    console.log('X:',x);
        console.log('Y:',y);

        target.x = x;
        target.y = y;
    }*/


    function scrollCheck() {
        if(document.body.scrollTop > height) animateHeader = false;
        else animateHeader = true;
    }

    function resize() {
        width = window.innerWidth;
        height = window.innerHeight;
        largeHeader.style.height = height+'px';
        canvas.width = width;
        canvas.height = height;
    }

    // animation
    function initAnimation() {
        animate();
        for(var i in points) {
            shiftPoint(points[i]);
        }
    }

    function animate() {
        if(animateHeader) {
            ctx.clearRect(0,0,width,height);
            for(var i in points) {
                // detect points in range
                if(Math.abs(getDistance(target, points[i])) < 4000) {
                    points[i].active = 0.3;
                    points[i].circle.active = 0.6;
                } else if(Math.abs(getDistance(target, points[i])) < 20000) {
                    points[i].active = 0.1;
                    points[i].circle.active = 0.3;
                } else if(Math.abs(getDistance(target, points[i])) < 40000) {
                    points[i].active = 0.02;
                    points[i].circle.active = 0.1;
                } else {
                    points[i].active = 0;
                    points[i].circle.active = 0;
                }

                drawLines(points[i]);
                points[i].circle.draw();
            }
        }
        requestAnimationFrame(animate);
    }

    function shiftPoint(p) {
        TweenLite.to(p, 1+1*Math.random(), {x:p.originX-50+Math.random()*100,
            y: p.originY-50+Math.random()*100, ease:Circ.easeInOut,
            onComplete: function() {
                shiftPoint(p);
            }});
    }

    // Canvas manipulation
    function drawLines(p) {
        if(!p.active) return;
        for(var i in p.closest) {
            ctx.beginPath();
            ctx.moveTo(p.x, p.y);
            ctx.lineTo(p.closest[i].x, p.closest[i].y);
            ctx.strokeStyle = 'rgba(156,217,249,'+ p.active+')';
            ctx.stroke();
        }
    }

    function Circle(pos,rad,color) {
        var _this = this;

        // constructor
        (function() {
            _this.pos = pos || null;
            _this.radius = rad || null;
            _this.color = color || null;
        })();

        this.draw = function() {
            if(!_this.active) return;
            ctx.beginPath();
            ctx.arc(_this.pos.x, _this.pos.y, _this.radius, 0, 2 * Math.PI, false);
            ctx.fillStyle = 'rgba(156,217,249,'+ _this.active+')';
            ctx.fill();
        };
    }

    // Util
    function getDistance(p1, p2) {
        return Math.pow(p1.x - p2.x, 2) + Math.pow(p1.y - p2.y, 2);
    }
    
})();