var mini = (function() {
    var s = /(?:[\w\-\\.#]+)+(?:\[\w+?=([\'"])?(?:\\\1|.)+?\1\])?|\*|>/ig,
    n = /^(?:[\w\-_]+)?\.([\w\-_]+)/,
    o = /^(?:[\w\-_]+)?#([\w\-_]+)/,
    k = /^([\w\*\-_]+)/,
    m = [null, null];
    function q(d, f) {
        f = f || document;
        var h = /^[\w\-_#]+$/.test(d);
        if (!h && f.querySelectorAll) {
            return r(f.querySelectorAll(d))
        }
        if (d.indexOf(",") > -1) {
            var y = d.split(/,/g),
            A = [],
            B = 0,
            a = y.length;
            for (; B < a; ++B) {
                A = A.concat(q(y[B], f))
            }
            return p(A)
        }
        var c = d.match(s),
        e = c.pop(),
        g = (e.match(o) || m)[1],
        z = !g && (e.match(n) || m)[1],
        j = !g && (e.match(k) || m)[1],
        b;
        if (z && !j && f.getElementsByClassName) {
            b = r(f.getElementsByClassName(z))
        } else {
            b = !g && r(f.getElementsByTagName(j || "*"));
            if (z) {
                b = l(b, "className", RegExp("(^|\\s)" + z + "(\\s|$)"))
            }
            if (g) {
                var i = f.getElementById(g);
                return i ? [i] : []
            }
        }
        return c[0] && b[0] ? t(c, b) : b
    }
    function r(d) {
        try {
            return Array.prototype.slice.call(d)
        } catch(e) {
            var b = [],
            a = 0,
            c = d.length;
            for (; a < c; ++a) {
                b[a] = d[a]
            }
            return b
        }
    }
    function t(i, b, d) {
        var a = i.pop();
        if (a === ">") {
            return t(i, b, true)
        }
        var A = [],
        g = -1,
        f = (a.match(o) || m)[1],
        z = !f && (a.match(n) || m)[1],
        j = !f && (a.match(k) || m)[1],
        y = -1,
        e,
        h,
        c;
        j = j && j.toLowerCase();
        while ((e = b[++y])) {
            h = e.parentNode;
            do {
                c = !j || j === "*" || j === h.nodeName.toLowerCase();
                c = c && (!f || h.id === f);
                c = c && (!z || RegExp("(^|\\s)" + z + "(\\s|$)").test(h.className));
                if (d || c) {
                    break
                }
            } while (( h = h . parentNode ));
            if (c) {
                A[++g] = e
            }
        }
        return i[0] && A[0] ? t(i, A) : A
    }
    var p = (function() {
        var b = +new Date();
        var a = (function() {
            var c = 1;
            return function(d) {
                var e = d[b],
                f = c++;
                if (!e) {
                    d[b] = f;
                    return true
                }
                return false
            }
        })();
        return function(c) {
            var d = c.length,
            h = [],
            e = -1,
            g = 0,
            f;
            for (; g < d; ++g) {
                f = c[g];
                if (a(f)) {
                    h[++e] = f
                }
            }
            b += 1;
            return h
        }
    })();
    function l(d, c, e) {
        var a = -1,
        f, g = -1,
        b = [];
        while ((f = d[++a])) {
            if (e.test(f[c])) {
                b[++g] = f
            }
        }
        return b
    }
    return q
})();
if (typeof Ylmf === "undefined") {
    var Ylmf = {}
}
Function.prototype.method = function(a, b) {
    this.prototype[a] = b;
    return this
};
if (!Array.prototype.forEach) {
    Array.method("forEach",
    function(d, e) {
        var c = e || window;
        for (var b = 0,
        a = this.length; b < a; ++b) {
            d.call(c, this[b], b, this)
        }
    }).method("every",
    function(d, e) {
        var c = e || window;
        for (var b = 0,
        a = this.length; b < a; ++b) {
            if (!d.call(c, this[b], b, this)) {
                return false
            }
        }
        return true
    }).method("some",
    function(d, e) {
        var c = e || window;
        for (var b = 0,
        a = this.length; b < a; ++b) {
            if (d.call(c, this[b], b, this)) {
                return true
            }
        }
        return false
    }).method("map",
    function(f, g) {
        var e = g || window;
        var b = [];
        for (var d = 0,
        c = this.length; d < c; ++d) {
            b.push(f.call(e, this[d], d, this))
        }
        return b
    }).method("filter",
    function(f, g) {
        var e = g || window;
        var b = [];
        for (var d = 0,
        c = this.length; d < c; ++d) {
            if (!f.call(e, this[d], d, this)) {
                continue
            }
            b.push(this[d])
        }
        return b
    }).method("indexOf",
    function(c, d) {
        var d = d || 0;
        for (var b = d,
        a = this.length; b < a; ++b) {
            if (this[b] === c) {
                return b
            }
        }
        return - 1
    }).method("lastIndexOf",
    function(b, c) {
        var c = c || this.length;
        if (c >= this.length) {
            c = this.length
        }
        if (c < 0) {
            c = this.length + c
        }
        for (var a = c; a >= 0; --a) {
            if (this[a] === b) {
                return a
            }
        }
        return - 1
    })
} (function() {
    Ylmf.register = function(a) {
        function b(d) {
            if (typeof d == "string") {
                var c = mini(d);
                if (!c || c == "" || typeof(c) == "undefined" == "undefined") {
                    return false
                }
                if (c.length == 1) {
                    this.el = c[0]
                } else {
                    if (c.length > 1) {
                        this.el = c
                    }
                }
            } else {
                if (d.nodeType == 1) {
                    this.el = d
                }
            }
        }
        b.method(a.each,
        function(e) {
            if (!this.el) {
                return
            }
            if (!this.el.length) {
                e.call(this, this.el)
            } else {
                for (var d = 0,
                c = this.el.length; d < c; ++d) {
                    e.call(this, this.el[d])
                }
            }
            return this
        }).method(a.hasClass,
        function(e, d) {
            this.each(function(g) {
                var f = g.className.split(/\s+/).toString();
                var c = (f.indexOf(e) > -1) ? true: false; (function() {
                    d(c)
                })()
            });
            return this
        }).method(a.addClass,
        function(c) {
            this.each(function(f) {
                var d = (c || "").split(/\s+/);
                for (var e = 0; e < d.length; e++) {
                    var g = d[e];
                    this.hasClass(f,
                    function(h) {
                        if (!h) {
                            f.className += (f.className ? " ": "") + g
                        }
                    })
                }
            });
            return this
        }).method(a.removeClass,
        function(d) {
            this.each(function(h) {
                if (d != undefined) {
                    var f = h.className.split(/\s+/);
                    var e = [];
                    for (var g = 0,
                    c = f.length; g < c; ++g) {
                        var j = f[g];
                        if (j != d) {
                            e.push(j)
                        }
                    }
                    h.className = e.join(" ")
                } else {
                    h.className = ""
                }
            });
            return this
        }).method(a.replaceClass,
        function(c, d) {
            this.removeClass(c);
            this.addClass(d);
            return this
        }).method(a.setStyle,
        function(d, c) {
            this.each(function(e) {
                e.style[d] = c
            });
            return this
        }).method(a.setCSS,
        function(c) {
            for (var d in c) {
                if (!c.hasOwnProperty(d)) {
                    continue
                }
                this.setStyle(d, c[d])
            }
            return this
        }).method(a.getStyle,
        function(e, d) {
            var c = null;
            if (document.defaultView) {
                c = document.defaultView.getComputedStyle(this.el, null).getPropertyValue(e)
            } else {
                e = e.replace(/\-([a-z])([a-z]?)/ig,
                function(h, g, f) {
                    return g.toUpperCase() + f.toLowerCase()
                });
                c = this.el.currentStyle[e]
            }
            d.call(this, c);
            return this
        }).method(a.show,
        function(c) {
            if (c == 0) {
                this.setStyle("display", "")
            } else {
                if (c == 1) {
                    this.setStyle("display", "")
                } else {
                    this.setStyle("display", "block")
                }
            }
            return this
        }).method(a.hide,
        function() {
            this.setStyle("display", "none");
            return this
        }).method(a.toggle,
        function(c) {
            this.each(function(d) {
                if (d.style.display == "none") {
                    if (c) {
                        c == 1 ? d.style.display = "inline": d.style.display = ""
                    } else {
                        d.style.display = "block"
                    }
                } else {
                    d.style.display = "block"
                }
            });
            return this
        }).method(a.on,
        function(d, c) {
            var e = function(g) {
                var h = function() {
                    c(g)
                };
                if (window.addEventListener) {
                    g.addEventListener(d, h, false)
                } else {
                    if (window.attachEvent) {
                        g.attachEvent("on" + d, h)
                    }
                }
            };
            if (!this.el) {
                return
            }
            if (this.el.length == 0) {
                e(this.el)
            } else {
                this.each(function(f) {
                    e(f)
                })
            }
            return this
        }).method(a.getRect,
        function(c) {
            var d = this.el.getBoundingClientRect();
            c.call(this, d);
            return this
        }).method(a.create,
        function(d, e, c) {
            var d = document.createElement(d);
            for (prop in e) {
                d.setAttribute(prop, e[prop])
            }
            if (c) {
                c.call(this, d)
            }
            return this
        }).method(a.append,
        function(c) {
            this.el.appendChild(c);
            return this
        }).method(a.remove,
        function(c) {
            if (c) {
                this.el.removeChild(c)
            }
            return this
        });
        window[a.namespace] = function(c) {
            return new b(c)
        };
        window[a.namespace].forEach = Array.prototype.forEach;
        window[a.namespace].every = Array.prototype.every;
        window[a.namespace].some = Array.prototype.some;
        window[a.namespace].map = Array.prototype.map;
        window[a.namespace].filter = Array.prototype.filter;
        Ylmf.extendChain = function(c, d) {
            b.method(c, d)
        }
    }
})();
Ylmf.register({
    namespace: "YLMF",
    each: "each",
    addClass: "addClass",
    hasClass: "hasClass",
    removeClass: "removeClass",
    replaceClass: "replaceClass",
    setStyle: "setStyle",
    getStyle: "getStyle",
    setCSS: "setCSS",
    show: "show",
    hide: "hide",
    toggle: "toggle",
    on: "on",
    getRect: "getRect",
    append: "append",
    create: "create",
    remove: "remove"
});
var Yl = {
    getHost: function(a) {
        var b = a || location.host,
        c = b.indexOf(":");
        return (c == -1) ? b: b.substring(0, c)
    },
    getFocus: function(b) {
        var a = b.createTextRange();
        a.moveStart("character", b.value.length);
        a.collapse(true);
        a.select()
    },
    loadFrame: function(a, b) {
        if (Browser.isIE) {
            a.onreadystatechange = function() {
                b()
            }
        } else {
            a.onload = function() {
                b()
            }
        }
    },
    trim: function(a) {
        a = a.replace(/(^\u3000+)|(\u3000+$)/g, "");
        a = a.replace(/(^ +)|( +$)/g, "");
        return a
    },
    encodeText: function(a) {
        a = a.replace(/</g, "&lt;");
        a = a.replace(/>/g, "&gt;");
        a = a.replace(/\'/g, "&#39;");
        a = a.replace(/\"/g, "&#34;");
        a = a.replace(/\\/g, "&#92;");
        a = a.replace(/\[/g, "&#91;");
        a = a.replace(/\]/g, "&#93;");
        return a
    },
    decodeHtml: function(a) {
        a = a.replace(/&lt;/g, "<");
        a = a.replace(/&gt;/g, ">");
        a = a.replace(/&#39;/g, "'");
        a = a.replace(/&#34;/g, '"');
        a = a.replace(/&#92;/g, "\\");
        a = a.replace(/&#91;/g, "[");
        a = a.replace(/\&#93;/g, "]");
        return a
    },
    createFrame: function(e) {
        if (!e || !e.src) {
            return
        }
        var d = e.src,
        a = e.width || "100%",
        c = e.height || "100%",
        b = format('<iframe src="#{src}" width="#{width}" height="#{height}" scrolling="no" frameborder="0" allowtransparency="true"></iframe>', {
            src: d,
            width: a,
            height: c
        });
        return b
    },
    getType: function(b) {
        var a;
        return ((a = typeof(b)) == "object" ? b == null && "null" || Object.prototype.toString.call(b).slice(8, -1) : a).toLowerCase()
    },
    setStyle: function(a, c) {
        var b = document.styleSheets[0];
        if (b.addRule) {
            a = a.split(",");
            for (var d = 0,
            e = a.length; d < e; d++) {
                b.addRule(a[d], c)
            }
        } else {
            if (b.insertRule) {
                b.insertRule(a + " { " + c + " }", b.cssRules.length)
            }
        }
    },
    addFav: function(a) {
        var a = a || document.getElementsByTagName("title")[0].innerHTML;
        if (document.all) {
            window.external.AddFavorite(location.href, a)
        } else {
            if (window.sidebar) {
                window.sidebar.addPanel(a, location.href, "")
            } else {
                if (window.opera && window.print) {
                    return true
                }
            }
        }
    },
    setHome: function(c, a) {
        if (!Browser.isIE) {
            alert("\u60a8\u7684\u6d4f\u89c8\u5668\u4e0d\u652f\u6301\u81ea\u52a8\u8bbe\u7f6e\u4e3b\u9875\uff0c\u8bf7\u4f7f\u7528\u6d4f\u89c8\u5668\u83dc\u5355\u624b\u52a8\u8bbe\u7f6e\u3002");
            return
        }
        var b = a;
        if (!b) {
            b = window.location.href
        }
        c.style.behavior = "url(#default#homepage)";
        c.setHomePage(b)
    }
},
Browser = (function() {
    var g = navigator.userAgent,
    j = 0,
    k = 0,
    f = 0,
    a = 0,
    d = 0,
    h = 0,
    b = 0,
    c;
    if (g.indexOf("Chrome") > -1 && /Chrome\/(\d+(\.d+)?)/.test(g)) {
        b = RegExp.$1
    }
    if (g.indexOf("Safari") > -1 && /Version\/(\d+(\.\d+)?)/.test(g)) {
        j = RegExp.$1
    }
    if (window.opera && /Opera(\s|\/)(\d+(\.\d+)?)/.test(g)) {
        f = RegExp.$2
    }
    if (g.indexOf("Gecko") > -1 && g.indexOf("KHTML") == -1 && /rv\:(\d+(\.\d+)?)/.test(g)) {
        d = RegExp.$1
    }
    if (/MSIE (\d+(\.\d+)?)/.test(g)) {
        a = RegExp.$1
    }
    if (/Firefox(\s|\/)(\d+(\.\d+)?)/.test(g)) {
        h = RegExp.$2
    }
    if (g.indexOf("KHTML") > -1 && /AppleWebKit\/([^\s]*)/.test(g)) {
        k = RegExp.$1
    }
    try {
        c = !!external.max_version
    } catch(e) {}
    function i() {
        var m = false;
        if (navigator.plugins) {
            for (var o = 0; o < navigator.plugins.length; o++) {
                if (navigator.plugins[o].name.toLowerCase().indexOf("shockwave flash") >= 0) {
                    m = true
                }
            }
        }
        if (!m) {
            try {
                var n = new ActiveXObject("ShockwaveFlash.ShockwaveFlash");
                if (n) {
                    m = true
                }
            } catch(l) {
                m = false
            }
        }
        return m
    }
    return ({
        isStrict: document.compatMode == "CSS1Compat",
        isChrome: b,
        isSafari: j,
        isWebkit: k,
        isOpera: f,
        isGecko: d,
        isIE: a,
        isFF: h,
        isMaxthon: c,
        isFlash: i(),
        isCookie: (navigator.cookieEnabled) ? true: false
    })
})(),
Cookie = {
    set: function(b, d, a, e, c) {
        if (typeof a == "undefined") {
            a = new Date(new Date().getTime() + 1000 * 3600 * 24 * 365)
        }
        document.cookie = b + "=" + escape(d) + ((a) ? "; expires=" + a.toGMTString() : "") + ((e) ? "; path=" + e: "; path=/") + ((c) ? ";domain=" + c: "")
    },
    get: function(b) {
        var a = document.cookie.match(new RegExp("(^| )" + b + "=([^;]*)(;|$)"));
        if (a != null) {
            return unescape(a[2])
        }
        return null
    },
    clear: function(a, c, b) {
        if (this.get(a)) {
            document.cookie = a + "=" + ((c) ? "; path=" + c: "; path=/") + ((b) ? "; domain=" + b: "") + ";expires=Fri, 02-Jan-1970 00:00:00 GMT"
        }
    }
};
Ajax = function(c, j) {
    var h;
    if (typeof XMLHttpRequest !== "undefined") {
        h = new XMLHttpRequest()
    } else {
        var b = ["Microsoft.XmlHttp", "MSXML2.XmlHttp", "MSXML2.XmlHttp.3.0", "MSXML2.XmlHttp.4.0", "MSXML2.XmlHttp.5.0"];
        for (var d = 0,
        a = b.length; d < a; d++) {
            try {
                h = new ActiveXObject(b[d]);
                break
            } catch(f) {}
        }
    }
    h.onreadystatechange = g;
    function g() {
        if (h.readyState < 4) {
            return
        }
        if (h.status !== 200) {
            return
        }
        if (h.readyState === 4) {
            j(h)
        }
    }
    h.open("GET", c, true);
    h.send("")
};
cache = (function() {
    var c = {};
    function e(f) {
        if (c[f]) {
            return c[f]
        }
        return null
    }
    function b(g, h, f) {
        if (!f) {
            c[g] = h
        } else {
            if (Yl.getType(c[g]) != "array") {
                c[g] = []
            }
            c[g].push(h)
        }
    }
    function d(f) {
        delete c[f]
    }
    function a(f) {
        return (e(f) == null) ? false: true
    }
    return {
        get: e,
        set: b,
        is: a,
        remove: d
    }
})();
format = function(g, c) {
    if (arguments.length > 1) {
        var i = format,
        f = /([.*+?^=!:${}()|[\]\/\\])/g,
        b = (i.left_delimiter || "{").replace(f, "\\$1"),
        d = (i.right_delimiter || "}").replace(f, "\\$1"),
        j = i._r1 || (i._r1 = new RegExp("#" + b + "([^" + b + d + "]+)" + d, "g")),
        h = i._r2 || (i._r2 = new RegExp("#" + b + "(\\d+)" + d, "g"));
        if (typeof(c) == "object") {
            return g.replace(j,
            function(l, k) {
                var m = c[k];
                if (typeof m == "function") {
                    m = m(k)
                }
                return typeof(m) == "undefined" ? "": m
            })
        } else {
            if (typeof(c) != "undefined") {
                var a = Array.prototype.slice.call(arguments, 1),
                e = a.length;
                return g.replace(h,
                function(k, l) {
                    l = parseInt(l, 10);
                    return (l >= e) ? k: a[l]
                })
            }
        }
    }
    return g
};
if (Browser.isIE == "6.0") {
    document.execCommand("BackgroundImageCache", false, true)
}
var Calendar = (function() {
    var g = [19416, 19168, 42352, 21717, 53856, 55632, 91476, 22176, 39632, 21970, 19168, 42422, 42192, 53840, 119381, 46400, 54944, 44450, 38320, 84343, 18800, 42160, 46261, 27216, 27968, 109396, 11104, 38256, 21234, 18800, 25958, 54432, 59984, 28309, 23248, 11104, 100067, 37600, 116951, 51536, 54432, 120998, 46416, 22176, 107956, 9680, 37584, 53938, 43344, 46423, 27808, 46416, 86869, 19872, 42416, 83315, 21168, 43432, 59728, 27296, 44710, 43856, 19296, 43748, 42352, 21088, 62051, 55632, 23383, 22176, 38608, 19925, 19152, 42192, 54484, 53840, 54616, 46400, 46752, 103846, 38320, 18864, 43380, 42160, 45690, 27216, 27968, 44870, 43872, 38256, 19189, 18800, 25776, 29859, 59984, 27480, 21952, 43872, 38613, 37600, 51552, 55636, 54432, 55888, 30034, 22176, 43959, 9680, 37584, 51893, 43344, 46240, 47780, 44368, 21977, 19360, 42416, 86390, 21168, 43312, 31060, 27296, 44368, 23378, 19296, 42726, 42208, 53856, 60005, 54576, 23200, 30371, 38608, 19415, 19152, 42192, 118966, 53840, 54560, 56645, 46496, 22224, 21938, 18864, 42359, 42160, 43600, 111189, 27936, 44448, 84835];
    var p = new Array("\u7532", "\u4e59", "\u4e19", "\u4e01", "\u620a", "\u5df1", "\u5e9a", "\u8f9b", "\u58ec", "\u7678");
    var q = new Array("\u5b50", "\u4e11", "\u5bc5", "\u536f", "\u8fb0", "\u5df3", "\u5348", "\u672a", "\u7533", "\u9149", "\u620c", "\u4ea5");
    var b = new Date();
    var e = b.getFullYear();
    var i = b.getMonth();
    var m = b.getDate();
    function r(s) {
        return (p[s % 10] + q[s % 12])
    }
    function h(u) {
        var s, t = 348;
        for (s = 32768; s > 8; s >>= 1) {
            t += (g[u - 1900] & s) ? 1 : 0
        }
        return (t + f(u))
    }
    function f(s) {
        if (a(s)) {
            return ((g[s - 1900] & 65536) ? 30 : 29)
        } else {
            return (0)
        }
    }
    function a(s) {
        return (g[s - 1900] & 15)
    }
    function j(t, s) {
        return (g[t - 1900] & (65536 >> s)) ? 30 : 29
    }
    function k(w) {
        var u, t = 0,
        s = 0;
        var v = new Date(1900, 0, 31);
        var x = (w - v) / 86400000;
        this.dayCyl = x + 40;
        this.monCyl = 14;
        for (u = 1900; u < 2050 && x > 0; u++) {
            s = h(u);
            x -= s;
            this.monCyl += 12
        }
        if (x < 0) {
            x += s;
            u--;
            this.monCyl -= 12
        }
        this.year = u;
        this.yearCyl = u - 1864;
        t = a(u);
        this.isLeap = false;
        for (u = 1; u < 13 && x > 0; u++) {
            if (t > 0 && u == (t + 1) && this.isLeap == false) {--u;
                this.isLeap = true;
                s = f(this.year)
            } else {
                s = j(this.year, u)
            }
            if (this.isLeap == true && u == (t + 1)) {
                this.isLeap = false
            }
            x -= s;
            if (this.isLeap == false) {
                this.monCyl++
            }
        }
        if (x == 0 && t > 0 && u == t + 1) {
            if (this.isLeap) {
                this.isLeap = false
            } else {
                this.isLeap = true; --u; --this.monCyl
            }
        }
        if (x < 0) {
            x += s; --u; --this.monCyl
        }
        this.month = u;
        this.day = x + 1
    }
    function l(t, x) {
        var v = ["\u65e5", "\u4e00", "\u4e8c", "\u4e09", "\u56db", "\u4e94", "\u516d", "\u4e03", "\u516b", "\u4e5d", "\u5341"];
        var u = ["\u521d", "\u5341", "\u5eff", "\u5345"];
        var w;
        if (t > 10) {
            w = "\u5341" + v[t - 10]
        } else {
            w = v[t]
        }
        if (w == "\u4e00") {
            w = "\u6b63"
        }
        w += "\u6708";
        switch (x) {
        case 10:
            w += "\u521d\u5341";
            break;
        case 20:
            w += "\u4e8c\u5341";
            break;
        case 30:
            w += "\u4e09\u5341";
            break;
        default:
            w += u[Math.floor(x / 10)];
            w += v[parseInt(x % 10)]
        }
        return (w)
    }
    function n() {
        var t = new k(new Date(e, i, m));
        var s = l(t.month, t.day);
        return (s)
    }
    function d() {
        var u = "\u65e5\u4e00\u4e8c\u4e09\u56db\u4e94\u516d";
        var t = '<a href="http://tool.114la.com/live/calendar/" rel="nr" title="\u70b9\u51fb\u67e5\u770b\u4e07\u5e74\u5386">#{MM}\u6708#{DD}\u65e5 \u661f\u671f#{week} </a>';
        var s = format(t, {
            YY: e,
            MM: i + 1,
            DD: m,
            week: u.charAt(b.getDay())
        });
        return s
    }
    function c() {
        m = m + 1;
        var s = i < 9 ? ("0" + (i + 1)) : i + 1;
        var t = m + 1 < 10 ? ("0" + m) : m;
        return (e + "-" + s + "-" + t)
    }
    function o() {
        var s = '<a href="http://tool.114la.com/live/calendar/" rel="nr" title="\u70b9\u51fb\u67e5\u770b\u4e07\u5e74\u5386" style="margin-right:0;">\u519c\u5386 ' + n() + "</a>";
        return s
    }
    return {
        day: d,
        cnday: o,
        date: c
    }
})();
var _hmt = _hmt || []; (function($) {
    $.type = function(o) {
        var _toS = Object.prototype.toString;
        var _types = {
            "undefined": "undefined",
            number: "number",
            "boolean": "boolean",
            string: "string",
            "[object Function]": "function",
            "[object RegExp]": "regexp",
            "[object Array]": "array",
            "[object Date]": "date",
            "[object Error]": "error"
        };
        return _types[typeof o] || _types[_toS.call(o)] || (o ? "object": "null")
    };
    var $specialChars = {
        "\b": "\\b",
        "\t": "\\t",
        "\n": "\\n",
        "\f": "\\f",
        "\r": "\\r",
        '"': '\\"',
        "\\": "\\\\"
    };
    var $replaceChars = function(chr) {
        return $specialChars[chr] || "\\u00" + Math.floor(chr.charCodeAt() / 16).toString(16) + (chr.charCodeAt() % 16).toString(16)
    };
    $.toJSON = function(o) {
        var s = [];
        switch ($.type(o)) {
        case "undefined":
            return "undefined";
            break;
        case "null":
            return "null";
            break;
        case "number":
        case "boolean":
        case "date":
        case "function":
            return o.toString();
            break;
        case "string":
            return '"' + o.replace(/[\x00-\x1f\\"]/g, $replaceChars) + '"';
            break;
        case "array":
            for (var i = 0,
            l = o.length; i < l; i++) {
                s.push($.toJSON(o[i]))
            }
            return "[" + s.join(",") + "]";
            break;
        case "error":
        case "object":
            for (var p in o) {
                s.push('"' + p + '":' + $.toJSON(o[p]))
            }
            return "{" + s.join(",") + "}";
            break;
        default:
            return "";
            break
        }
    };
    $.evalJSON = function(s) {
        if ($.type(s) != "string" || !s.length) {
            return null
        }
        return eval("(" + s + ")")
    }
})(jQuery);
var Config = {
    Search: {
        web: {
            action: "http://www.sogou.com/sogou",
            name: "query",
            btn: "\u641c \u7d22",
            img: ["images/sogou.png?v2.0", "\u767e\u5ea6\u9996\u9875"],
            url: "http://www.sogou.com/index.php?pid=" + BaiduTn.pid + "&ie=" + BaiduTn.ie,
            params: {
                pid: BaiduTn.pid,
                ie: BaiduTn.ie
            }
        },
        mp3: {
            action: "http://music.baidu.com/search",
            name: "key",
            btn: "\u767e\u5ea6\u4e00\u4e0b",
            img: ["images/baidu.png?v2.0", "\u767e\u5ea6\u9996\u9875"],
            url: "http://music.baidu.com/?ie=utf-8&tn=" + BaiduTn.tn + "&ch=" + BaiduTn.ch,
            params: {
                tn: BaiduTn.tn,
                ch: BaiduTn.ch,
                ie: "utf-8"
            }
        },
        video: {
            action: "http://video.baidu.com/v",
            name: "word",
            btn: "\u767e\u5ea6\u89c6\u9891",
            img: ["images/baidu.png?v2.0", "\u767e\u5ea6\u9996\u9875"],
            url: "http://video.baidu.com/",
            params: {
                ie: "utf-8"
            }
        },
        image: {
            action: "http://image.baidu.com/i",
            name: "word",
            btn: "\u767e\u5ea6\u4e00\u4e0b",
            img: ["images/baidu.png?v2.0", "\u767e\u5ea6\u9996\u9875"],
            url: "http://image.baidu.com/",
            params: {
                ct: "201326592",
                cl: "2",
                pv: "",
                lm: "-1",
                ie: "utf-8"
            }
        },
        zhidao: {
            action: "http://zhidao.baidu.com/q",
            name: "word",
            btn: "\u767e\u5ea6\u4e00\u4e0b",
            img: ["images/baidu.png?v2.0", "\u767e\u5ea6\u9996\u9875"],
            url: "http://zhidao.baidu.com/q?pt=ylmf_ik",
            params: {
                tn: "ikaslist",
                ct: "17",
                pt: "ylmf_ik"
            }
        },
        taobao: {
            action: "http://search8.taobao.com/browse/search_auction.htm",
            name: "q",
            btn: "\u6dd8\u5b9d\u641c\u7d22",
            img: ["images/taobao.gif?v2.0", "\u6dd8\u5b9d\u7f51"],
            url: "http://www.taobao.com/",
            params: {
                pid: "mm_33597634_3422071_11069807",
                unid: "114la",
                commend: "all",
                search_type: "action",
                user_action: "initiative",
                f: "D9_5_1",
                at_topsearch: "1",
                sid: "(05ba391dbdcada4634d4077c189eeef7)",
                sort: "",
                spercent: "0"
            }
        },
        baike: {
            action: "http://baike.baidu.com/searchword/",
            name: "word",
            btn: "\u641c\u7d22\u8bcd\u6761",
            img: ["images/baidu.png?v2.0", "\u767e\u5ea6\u9996\u9875"],
            url: "http://baike.baidu.com/",
            params: {
                tn: "baiduWikiSearch",
                submit: "search",
                pn: "0",
                rn: "10",
                ct: "17",
                lm: "0"
            }
        },
        ditu: {
            action: "http://map.baidu.com/m",
            name: "word",
            btn: "\u641c\u7d22\u5730\u56fe",
            img: ["images/baidu.png", "\u767e\u5ea6\u5730\u56fe"],
            url: "http://map.baidu.com/",
            params: {
                ie: "utf-8"
            }
        },
        computer: {
            action: "http://search.yesky.com/searchproduct.do",
            name: "wd",
            btn: "\u641c \u7d22",
            img: ["images/yesky.gif", "\u5929\u6781\u7535\u8111"],
            url: "http://product.yesky.com/",
            params: {
                ie: "utf-8"
            }
        }
    },
    Mail: [{
        val: 0
    },
    {
        action: "http://reg.163.com/CheckUser.jsp",
        params: {
            url: "http://entry.mail.163.com/coremail/fcg/ntesdoor2?lightweight=1&verifycookie=1&language=-1&style=15",
            username: "#{u}",
            password: "#{p}"
        }
    },
    {
        action: "https://reg.163.com/logins.jsp",
        params: {
            domain: "126.com",
            username: "#{u}@126.com",
            password: "#{p}",
            url: "http://entry.mail.126.com/cgi/ntesdoor?lightweight%3D1%26verifycookie%3D1%26language%3D0%26style%3D-1"
        }
    },
    {
        action: "https://ssl1.vip.163.com/logon.m",
        params: {
            username: "#{u}",
            password: "#{p}",
            enterVip: true
        }
    },
    {
        action: "http://mail.sina.com.cn/cgi-bin/login.cgi",
        params: {
            u: "#{u}",
            psw: "#{p}"
        }
    },
    {
        action: "http://vip.sina.com.cn/cgi-bin/login.cgi",
        params: {
            user: "#{u}",
            pass: "#{p}"
        }
    },
    {
        action: "https://edit.bjs.yahoo.com/config/login",
        params: {
            login: "#{u}@yahoo.com.cn",
            passwd: "#{p}",
            domainss: "yahoo",
            ".intl": "cn",
            ".src": "ym"
        }
    },
    {
        action: "https://edit.bjs.yahoo.com/config/login",
        params: {
            login: "#{u}@yahoo.cn",
            passwd: "#{p}",
            domainss: "yahoocn",
            ".intl": "cn",
            ".done": "http://mail.aliyun.com/"
        }
    },
    {
        action: "http://passport.sohu.com/login.jsp",
        params: {
            loginid: "#{u}@sohu.com",
            passwd: "#{p}",
            fl: "1",
            vr: "1|1",
            appid: "1000",
            ru: "http://login.mail.sohu.com/servlet/LoginServlet",
            ct: "1173080990",
            sg: "5082635c77272088ae7241ccdf7cf062"
        }
    },
    {
        action: "http://login.mail.tom.com/cgi/login",
        params: {
            user: "#{u}",
            pass: "#{p}"
        }
    },
    {
        action: "http://passport.21cn.com/maillogin.jsp",
        params: {
            UserName: "#{u}@21cn.com",
            passwd: "#{p}",
            domainname: "21cn.com"
        }
    },
    {
        action: "https://reg.163.com/logins.jsp",
        params: {
            domain: "yeah.net",
            username: "#{u}@yeah.net",
            password: "#{p}",
            url: "http://entry.mail.yeah.net/cgi/ntesdoor?lightweight%3D1%26verifycookie%3D1%26style%3D-1"
        }
    },
    {
        action: "http://zx.passport.189.cn/Logon/UDBCommon/S/PassportLogin.aspx?PassportLoginRequest=3500000000400101%243qGTaeZcFhxvAWjKmUNeSXwAgn1LsgB7Baj1rQn96XNKuzpE%2baP%2b9Q6CDg1Bqmrnosfrnoa6ujbo%0aBzYxmWBAESIoGVwlaoSM4%2fMixUkU7%2fAcJ0L4Yrckifcqhk3rO22i",
        params: {
            __VIEWSTATE: "/wEPDwUKMTYxODg2ODExNQ9kFgJmD2QWDgIBDxYCHgVzdHlsZQUSdmlzaWJpbGl0eTp2aXNpYmxlFgICAQ8PFgIeBFRleHQFG+eUqOaIt+WQjeaIluWvhueggemUmeivr+OAgmRkAg0PDxYEHgtOYXZpZ2F0ZVVybAVIaHR0cDovL3Bhc3Nwb3J0LjE4OS5jbi9TZWxmUy9ML1JlZy9TZWxlY3QuYXNweD9EZXZpY2VObz0zNTAwMDAwMDAwNDAwMTAxHwEFByDms6jlhoxkZAIPDw8WAh8BBTRodHRwOi8vd3d3LjE4OS5jbi93ZWJtYWlsL2pzcC8xODltaXNjL3Y1L2Nzcy91ZGIuY3NzZGQCEQ8PFgIfAQUtaHR0cDovL3dlYm1haWw1LjE4OS5jbi93ZWJtYWlsL1VEQkxvZ2luUmV0dXJuZGQCEw8PFgIfAQUQMzUwMDAwMDAwMDQwMDEwMWRkAhUPDxYCHwEFDDEyNC4yMDUuNzcuOWRkAhcPDxYCHwEFDHZCWWdGcWRydTVrPWRkGAEFHl9fQ29udHJvbHNSZXF1aXJlUG9zdEJhY2tLZXlfXxYBBQtjYl9TYXZlTmFtZYevyftAQT5CX9s2VZJOrPsTLqDH",
            __EVENTVALIDATION: "/wEWCQLckeONBALT8dy8BQKd+7qdDgK/8ZbBBQKhwImNCwK1yJy1AQLhyKz0DgKh/9zICgKnqZGuBiPwFoYTVzM5HAbhLCKRJWRuEyet",
            txtUserID: "#{u}",
            txtPwd: "#{p}"
        }
    },
    {
        action: "https://mail.10086.cn/Login/Login.ashx",
        params: {
            UserName: "#{u}",
            Password: "#{p}",
            ClientId: "5028",
            type: "mail"
        }
    },
    {
        action: "http://passport.baidu.com/?login",
        params: {
            u: "http://passport.baidu.com/center",
            username: "#{u}",
            password: "#{p}"
        }
    },

    {
        action: "http://passport.renren.com/PLogin.do",
        params: {
            email: "#{u}",
            password: "#{p}",
            origURL: "http://www.renren.com/Home.do",
            domain: "renren.com"
        }
    },
    {
        action: "http://passport.51.com/login.5p",
        params: {
            passport_51_user: "#{u}",
            passport_51_password: "#{p}",
            gourl: "http://my.51.com%2Fwebim%2Findex.php"
        }
    },
    {
        action: "http://passport.sohu.com/login.jsp",
        params: {
            loginid: "#{u}@chinaren.com",
            passwd: "#{p}",
            fl: "1",
            vr: "1|1",
            appid: "1005",
            ru: "http://profile.chinaren.com/urs/setcookie.jsp?burl=http://alumni.chinaren.com/",
            ct: "1174378209",
            sg: "84ff7b2e1d8f3dc46c6d17bb83fe72bd"
        }
    }],
    Track: [["js_mailSubmit", {
        n: "\u90ae\u7bb1\u767b\u5f55",
        u: "\u90ae\u7bb1\u767b\u5f55",
        q: 0
    }]]
};
function getProId(a) {
    var b;
    CityArr.forEach(function(d, c, e) {
        if (d[0] === a) {
            b = d[2]
        }
    });
    return b
}
function getCityId(a, b) {
    var c;
    CityArr.forEach(function(e, d, f) {
        if (e[0] === b && e[1] === a) {
            c = e[2]
        }
    });
    return c
};
var atxt = false,
canAddurl = false;
var local = window.location.href;
var SID = Cookie.get("SID");
var SIDU = Cookie.get("SIDU");
if (SIDU) {
    SIDU = SIDU.split(":");
    var SIDU_user = decodeURIComponent(SIDU[1]),
    SIDU_id = SIDU[0];
    $("#cbLogin").empty().html("<span>\u4f60\u597d\uff0c" + SIDU_user + "<b>(" + SIDU_id + ')</b></span><a href="javascript:;" id="logout" target="_self">[\u9000\u51fa]</a><a href="http://115.com">\u6211\u7684\u7f51\u76d8</a>');
    canAddurl = true
}
var MailLogin = {
    userNameGotFocus: function() {
        var a = $("#mail .mailPrompt"),
        e = $("#js_mailLogin"),
        c = $("#js_mailUsername"),
        d = $("#js_mailPassWord"),
        b = $("#mail .mailPromptPw");
        if ($.browser.msie && ($.browser.version == "6.0") && !$.support.style) {
            c.val("")
        }
        if (c.val("") !== "") {
            a.hide()
        }
        c.on("focus",
        function(f) {
            e.show();
            $("#js_eMail").hasClass("e-mailActived",
            function(g) {
                if (!g) {
                    $("#js_eMail").addClass("e-mailActived")
                }
            });
            a.hide()
        }).on("blur",
        function(f) {
            if (f.value === "") {
                a.show()
            }
        });
        d.on("focus",
        function(f) {
            b.hide()
        }).on("blur",
        function(f) {
            if (f.value === "") {
                b.show()
            }
        })
    },
    flag: false,
    mailCache: [],
    sendMail: function() {
        var g = $("#js_mailUsername").val(),
        b = $("#js_mailPassWord").val(),
        e = $("#mail"),
        a = $("#js_eMailList").attr("selectIndex"),
        c = Config.Mail[a],
        d = {
            u: g,
            p: b
        };
        if (Yl.trim(d.u) == "") {
            alert("\u7528\u6237\u540d\u4e0d\u80fd\u4e3a\u7a7a\uff01");
            $("#js_mailUsername").focus();
            return
        }
        if (Yl.trim(d.p) == "") {
            alert("\u5bc6\u7801\u4e0d\u80fd\u4e3a\u7a7a\uff01");
            $("#js_mailPassWord").focus();
            return
        }
        e.attr("action", c.action);
        var f = "";
        $.each(c.params,
        function(h, j) {
            f += '<input type="hidden" name="' + h + '" value="' + format(c.params[h], d) + '" />'
        });
        MailLogin.mailCache.push(f);
        $("#subFromMail").html(f).submit();
        $("#js_mailPassWord").val("")
    }
};
function tdate() {
    var c = new Date();
    var f = c.getMonth() + 1;
    var d = c.getHours();
    var b = c.getMinutes();
    d = d < 10 ? "0" + d: d;
    b = b < 10 ? "0" + b: b;
    function e() {
        this.length = e.arguments.length;
        for (var g = 0; g < this.length; g++) {
            this[g + 1] = e.arguments[g]
        }
    }
    var a = new e("\u661f\u671f\u65e5", "\u661f\u671f\u4e00", "\u661f\u671f\u4e8c", "\u661f\u671f\u4e09", "\u661f\u671f\u56db", "\u661f\u671f\u4e94", "\u661f\u671f\u516d");
    $("#t_date").html(" " + f + "\u6708" + c.getDate() + "\u65e5 " + a[c.getDay() + 1] + " ")
}
tdate();
function GetTime(e) {
    var c = new Date();
    var g = c.getFullYear();
    var f = c.getMonth() + 1;
    var b = c.getDate();
    var d = c.getHours();
    var a = c.getMinutes();
    f = f < 10 ? "0" + f: f;
    b = b < 10 ? "0" + b: b;
    $(e).attr("value", g + "-" + f + "-" + b)
}
GetTime($("#jp_today,#ht_today"));
var kuxun = (function() {
    function EncodeUtf8(s1) {
        var s = escape(s1);
        var sa = s.split("%");
        var retV = "";
        if (sa[0] != "") {
            retV = sa[0]
        }
        for (var i = 1; i < sa.length; i++) {
            if (sa[i].substring(0, 1) == "u") {
                retV += Hex2Utf8(Str2Hex(sa[i].substring(1, 5)))
            } else {
                retV += "%" + sa[i]
            }
        }
        return retV
    }
    function Str2Hex(s) {
        var c = "";
        var n;
        var ss = "0123456789ABCDEF";
        var digS = "";
        for (var i = 0; i < s.length; i++) {
            c = s.charAt(i);
            n = ss.indexOf(c);
            digS += Dec2Dig(eval(n))
        }
        return digS
    }
    function Dec2Dig(n1) {
        var s = "";
        var n2 = 0;
        for (var i = 0; i < 4; i++) {
            n2 = Math.pow(2, 3 - i);
            if (n1 >= n2) {
                s += "1";
                n1 = n1 - n2
            } else {
                s += "0"
            }
        }
        return s
    }
    function Dig2Dec(s) {
        var retV = 0;
        if (s.length == 4) {
            for (var i = 0; i < 4; i++) {
                retV += eval(s.charAt(i)) * Math.pow(2, 3 - i)
            }
            return retV
        }
        return - 1
    }
    function Hex2Utf8(s) {
        var retS = "";
        var tempS = "";
        var ss = "";
        if (s.length == 16) {
            tempS = "1110" + s.substring(0, 4);
            tempS += "10" + s.substring(4, 10);
            tempS += "10" + s.substring(10, 16);
            var sss = "0123456789ABCDEF";
            for (var i = 0; i < 3; i++) {
                retS += "%";
                ss = tempS.substring(i * 8, (eval(i) + 1) * 8);
                retS += sss.charAt(Dig2Dec(ss.substring(0, 4)));
                retS += sss.charAt(Dig2Dec(ss.substring(4, 8)))
            }
            return retS
        }
        return ""
    }
    return {
        searchTicket: function() {
            var _q = $("#jP_startCity").val();
            var _k = $("#jP_toCity").val();
            var _d = $("#jp_today").val();
            var _kw = "http://u.ctrip.com/union/CtripRedirect.aspx?TypeID=20&FlightWay=0";
            if (_q == "") {
                alert("\u8bf7\u8f93\u5165\u51fa\u53d1\u5730!")
            } else {
                _q = EncodeUtf8(EncodeUtf8(_q))
            }
            if (_k == "") {
                alert("\u8bf7\u8f93\u5165\u5230\u8fbe\u5730!")
            } else {
                _k = EncodeUtf8(EncodeUtf8(_k))
            }
            if (_d == "") {
                alert("\u8bf7\u8f93\u5165\u8d77\u98de\u65e5\u671f!")
            }
            _kw += "&StartCity=" + _q + "&DestCity=" + _k + "&DepartDate=" + _d + "&sid=354666&allianceid=12868";
            if (_q != "" && _k != "" && _d != "") {
                window.open(_kw)
            }
        },
        searchHotel: function() {
            var _q = $("#ht_city").val();
            var _k = $("#ht_key").val();
            var _d = $("#ht_today").val();
            var _kw = "http://u.ctrip.com/union/CtripRedirect.aspx?TypeID=10";
            if (_q != "") {
                _q = EncodeUtf8(EncodeUtf8(_q))
            } else {
                alert("\u8bf7\u8f93\u5165\u5165\u4f4f\u57ce\u5e02\uff01")
            }
            if (_d == "") {
                alert("\u8bf7\u8f93\u5165\u5165\u4f4f\u65e5\u671f\uff01")
            }
            if (_k != "") {
                _k = EncodeUtf8(EncodeUtf8(_k))
            }
            _kw += "&CityName=" + _q + "&CheckInDate=" + _d + "&CheckOutDate=" + _d + "&HotelName=" + _k + "&sid=354666&allianceid=12868";
            if (_q != "" && _d != "") {
                window.open(_kw)
            }
        },
        searchTravel: function() {
            var _q = $("#travel_q").val();
            var _k = $("#travel_k").val();
            var _kw = "http://u.ctrip.com/union/CtripRedirect.aspx?TypeID=30";
            if (_q == "") {
                alert("\u8bf7\u8f93\u5165\u51fa\u53d1\u5730\uff01")
            } else {
                _q = EncodeUtf8(EncodeUtf8(_q))
            }
            if (_k == "") {} else {
                _k = EncodeUtf8(EncodeUtf8(_k))
            }
            _kw += "&StartCity=" + _q + "&SearchValue=" + _k + "&Channel=1&CurrentTab=0&sid=354666&allianceid=12868";
            if (_q != "") {
                window.open(_kw)
            }
        }
    }
})();
$(document).ready(function() {
    $("#searchWord").focus();
    $(window).bind("resize",
    function() {
        wdwd = $(document).width();
        if (wdwd < 1280) {
            $("html").removeAttr("id")
        } else {
            $("html").attr("id", "widescreen")
        }
    });
    var f = (function() {
        function h(j) {
            $("#searchForm").attr("action", j.action);
            $("#searchWord").attr("name", j.name);
            $("#searchSubmit ").html(j.btn);
            $("#vgo").attr("href", j.url);
            $("#vgo img").attr("src", j.img[0]).attr("alt", j.img[1]);
            function i(n) {
                for (var m = 0,
                l = n.length; m < l; m++) {
                    $("#searchForm").remove(n[m])
                }
                return []
            }
            $("#parms").empty();
            for (var k in j.params) {
                YLMF("#parms").create("input", {
                    name: k,
                    value: j.params[k],
                    type: "hidden"
                },
                function(l) {
                    this.append(l)
                })
            }
        }
        $("#searchWord").hover(function() {
            $(this).focus()
        });
        return {
            set: h
        }
    })();
    var a = false,
    g = false,
    d = true;
    $(".cash").click(function() {
        $(".deno").show();
        a = false;
        return false
    });
    $(".deno li").bind({
        click: function() {
            $(".deno").hide();
            $(".cash").html($(this).text());
            var h = $(this).attr("rel");
            $('input[name="parvalue"]').val(h)
        },
        mouseover: function() {
            $(this).addClass("hover")
        },
        mouseout: function() {
            $(this).removeClass("hover")
        }
    });
    $("#showmail").click(function() {
        $("#js_eMailList").toggle();
        g = false;
        return false
    });
    $("ul.eMail-list li").bind({
        click: function() {
            var h = $(this).attr("class");
            if (h == "no hover") {
                return false
            } else {
                $("#js_eMailList").hide().attr("selectindex", $(this).attr("dn"));
                $("#showmail em").html($(this).text());
                var k = [{
                    sou: "@vip.163.com",
                    tar: "@vip.163..."
                },
                {
                    sou: "@vip.sina.com",
                    tar: "@vip.sina..."
                },
                {
                    sou: "@yahoo.com.cn",
                    tar: "@yahoo.c.."
                }];
                for (var j = 0; j < k.length; j++) {
                    if (Yl.trim($(this).html().toString()) === k[j].sou) {
                        $("#showmail em").html(k[j].tar)
                    }
                    continue
                }
            }
        },
        mouseover: function() {
            $(this).addClass("hover")
        },
        mouseout: function() {
            $(this).removeClass("hover")
        }
    });

    $(".serCam").bind({
        mouseover: function() {
            $(this).addClass("active")
        },
        mouseout: function() {
            $(this).removeClass("active")
        }
    });
    $(".serCam ul li").bind({
        click: function() {
            $(".serCam").removeClass("active");
            $("#meth").html($(this).text());
            var h = $(this).attr("rel");
            f.set(Config.Search[h]);
            $("#searchWord").focus()
        },
        mouseover: function() {
            $(this).addClass("hover")
        },
        mouseout: function() {
            $(this).removeClass("hover")
        }
    });
    $("a.login").bind({
        click: function() {
            $(".master").toggle();
            $("#userID").focus()
        },
        mouseover: function() {
            d = true
        },
        mouseout: function() {
            d = false;
            return false
        }
    });
    $(".master").hover(function() {
        d = true
    },
    function() {
        d = false;
        return false
    });
    $("#msClose").click(function() {
        $(".master").hide();
        d = false;
        return false
    });
    $(document).bind("click",
    function() {
        if (!a) {
            $(".deno").hide()
        }
        if (!g) {
            $("#js_eMailList").hide()
        }
        if (!d) {
            $(".master").hide();
            $("#globalMask").remove();
            d = true
        }
    }); (function() {
        if (typeof($(".useful")[0]) != "undefined") {
            var h = $(".useful").height() + $(".content").height() + 22,
            i = $(".useful").position();
            $(".managLink").height(h).css({
                right: i.left,
                top: i.top
            })
        }
    })();
    $(".ucom").find("li").hover(function() {
        $(this).toggleClass("hover")
    });
    function b(i, h) {
        var j = '<div class="usealert" num="' + h + '">' + i + "</div>";
        $(".mtop").append(j);
        $(".usealert").show().animate({
            left: "120px"
        },
        {
            duration: "fast"
        });
        setTimeout(function() {
            $(".usealert[num='" + h + "']").remove()
        },
        3000)
    }
    $(".setting, #use_url li.add").live("click",
    function() {
        var h = '<div id="globalMask"></div>';
        $("body").append(h);
        $(".managLink").show()
    }); (function() {
        if (SIDU) {
            $.ajax({
                url: local + "fav/index.php?action=get",
                type: "post",
                success: function(r) {
                    _state = r.state;
                    if (_state == true) {
                        i = r.data;
                        if (typeof i[0] == "undefined") {
                            var q;
                            if (window.localStorage) {
                                q = localStorage.getItem("urlTemp")
                            } else {
                                q = Cookie.get("urlTemp")
                            }
                            q = $.evalJSON(q);
                            c(q)
                        } else {
                            c(i)
                        }
                    } else {
                        alert("\u52a0\u8f7d\u7f51\u5740\u6536\u85cf\u5931\u8d25\uff0c\u8bf7\u7a0d\u540e\u518d\u8bd5~")
                    }
                }
            })
        } else {
            if (window.localStorage) {
                var l = localStorage.getItem("urlTemp_manage")
            } else {
                var l = Cookie.get("urlTemp_manage")
            }
            if (!l) {
                var n = [],
                j = "";
                $("#use_url").find("a").each(function(r) {
                    var q = $(this).attr("href"),
                    t = $(this).html(),
                    u = $(this).parent().attr("data-id"),
                    s = {};
                    s.href = q;
                    s.title = t;
                    s.id = u;
                    if ($(this).hasClass("ico")) {
                        s.style = $(this).attr("class")
                    }
                    n.push(s)
                });
                if (window.localStorage) {
                    localStorage.setItem("urlTemp", $.toJSON(n))
                } else {
                    Cookie.set("urlTemp", $.toJSON(n))
                }
                var m = "";
                $(n).each(function(r, q) {
                    if (q.style) {
                        m += '<li data-id="' + q.id + '" data-url="' + q.href + '" data-style="' + q.style + '"><span>' + q.title + '</span><a class="edit" title="\u7f16\u8f91"></a><a class="cancel" title="\u5220\u9664"></a></li>'
                    } else {
                        m += '<li data-id="' + q.id + '" data-url="' + q.href + '"><span>' + q.title + '</span><a class="edit" title="\u7f16\u8f91"></a><a class="cancel" title="\u5220\u9664"></a></li>'
                    }
                });
                $(".argulis").html(m)
            } else {
                $("#reset").css({
                    visibility: "visible"
                });
                atxt = true;
                var i = $.evalJSON(l);
                c(i)
            }
        }
        var p = $(".argulis").find("li").size(),
        k = $("button#operUrl"),
        h = false;
        k.attr("data-id", p);
        $(".argulis li").find(".edit").live("click",
        function() {
            k.html("\u4fee \u6539");
            $("#edtitle").val($(this).parent().find("span").html());
            $("#edurl").val($(this).parent().attr("data-url"));
            $(".inedits").find("button").attr("data-id", $(this).parent().attr("data-id"));
            h = true
        });
        $(".argulis li").find(".cancel").live("click",
        function() {
            var q = $(this).parent().attr("data-id");
            $(this).parent().remove();
            $(".ucom").find("li[data-id='" + q + "']").removeClass("added")
        });
        k.click(function() {
            var t = $("#edtitle"),
            r = $("#edurl"),
            s = $(this).attr("data-id");
            if (h) {
                $("li[data-id='" + s + "']").attr("data-url", r.val()).find("span").html(t.val());
                t.val("");
                r.val("");
                k.html("\u6dfb \u52a0");
                h = false;
                $("#reset").css({
                    visibility: "visible"
                });
                atxt = true;
                return false
            } else {
                if ($(".argulis li").size() >= 20) {
                    if (!canAddurl) {
                        o("\u767b\u5f55\u540e\u53ef\u6dfb\u52a0\u66f4\u591a\u7f51\u5740\uff0c\u5728\u4e0d\u540c\u7535\u8111\u90fd\u80fd\u770b\u5230\u6536\u85cf\u8bb0\u5f55~");
                        return false
                    }
                }
                if (t.val() == "") {
                    b("\u8bf7\u8f93\u5165\u7f51\u7ad9\u540d\u79f0~", 1);
                    t.focus();
                    return false
                } else {
                    if (r.val() == "") {
                        b("\u8bf7\u8f93\u5165\u7f51\u7ad9\u5730\u5740~", 2);
                        r.focus();
                        return false
                    } else {
                        if (r.val().indexOf("http://") == -1 && r.val().indexOf("https://") == -1) {
                            b("\u8bf7\u8f93\u5165\u6b63\u786e\u7684\u7f51\u5740~", 3);
                            r.focus();
                            return false
                        }
                    }
                }
                var q = '<li data-url="' + r.val() + '" data-id="' + $(this).attr("data-id") + '" selectable="true" group="0" dragobj="0"><span>' + t.val() + '</span><a class="edit" title="\u7f16\u8f91"></a><a class="cancel" title="\u5220\u9664"></a></li>';
                $(".argulis").append(q);
                t.val("");
                r.val("");
                $("#reset").css({
                    visibility: "visible"
                });
                atxt = true
            }
        });
        $("ol.ucom").find("li").click(function() {
            if ($(this).hasClass("added")) {
                b("\u60a8\u5df2\u7ecf\u6dfb\u52a0\u8fc7\u4e86\u00b7\u00b7\u00b7", 1);
                return false
            } else {
                if ($(".argulis li").size() >= 20) {
                    if (!canAddurl) {
                        o("\u767b\u5f55\u540e\u53ef\u6dfb\u52a0\u66f4\u591a\u7f51\u5740\uff0c\u5728\u4e0d\u540c\u7535\u8111\u90fd\u80fd\u770b\u5230\u6536\u85cf\u8bb0\u5f55~");
                        return false
                    }
                }
                var q = '<li data-id="' + $(this).attr("data-id") + '" data-url="' + $(this).attr("data-url") + '" dragobj="0" selectable="true" group="0"><span>' + $(this).html() + '</span><a class="edit" title="\u7f16\u8f91"></a><a class="cancel" title="\u5220\u9664"></a></li>';
                $(".argulis").append(q);
                $(this).addClass("added");
                $("#reset").css({
                    visibility: "visible"
                });
                atxt = true;
                updataDragPos()
            }
        });
        function o(r) {
            var q = '<div class="useAlert"><div class="useTitle"><h5>\u63d0\u793a</h5><a href="javascript:;"></a></div><p class="umsg"><i></i><em>' + r + '</em></p><div class="useSelt"><a id="openLogin">\u767b \u5f55</a> <a class="c">\u53d6 \u6d88</a></div></div>';
            $(".managLink").append(q)
        }
    })();
    function c(j) {
        var i = "",
        h = "";
        $(j).each(function(l, k) {
            if (k.style) {
                i += '<li data-id="' + k.id + '"><a href="' + k.href + '" class="' + k.style + '">' + k.title + "</a></li>";
                h += '<li data-id="' + k.id + '" data-url="' + k.href + '" data-style="' + k.style + '" dragobj="0" selectable="true" group="0"><span>' + k.title + '</span><a class="edit" title="\u7f16\u8f91"></a><a class="cancel" title="\u5220\u9664"></a></li>'
            } else {
                i += '<li data-id="' + k.id + '"><a href="' + k.href + '">' + k.title + "</a></li>";
                h += '<li data-id="' + k.id + '" data-url="' + k.href + '" dragobj="0" selectable="true" group="0"><span>' + k.title + '</span><a class="edit" title="\u7f16\u8f91"></a><a class="cancel" title="\u5220\u9664"></a></li>'
            }
            $(".ucom li").each(function() {
                if ($(this).attr("data-id") == k.id) {
                    $(this).addClass("added").attr("title", "\u5df2\u7ecf\u6dfb\u52a0")
                }
            })
        });
        i += '<li class="add"></li>';
        $("#use_url").html(i);
        $(".argulis").html(h)
    }
    $("#uclose").bind({
        click: function() {
            var i = [],
            j = "";
            $(".argulis li").each(function(l) {
                var k = $(this).attr("data-url"),
                n = $(this).find("span").html(),
                p = $(this).attr("data-id"),
                m = {};
                m.href = k;
                m.title = n;
                m.id = p;
                if (typeof($(this).attr("data-style")) != "undefined") {
                    m.style = $(this).attr("data-style")
                }
                i.push(m)
            });
            var h = "";
            $(i).each(function(l, k) {
                if (k.style) {
                    h += '<li data-id="' + k.id + '"><a href="' + k.href + '" class="' + k.style + '">' + k.title + "</a></li>"
                } else {
                    h += '<li data-id="' + k.id + '"><a href="' + k.href + '">' + k.title + "</a></li>"
                }
            });
            h += '<li class="add"></li>';
            $("#use_url").html(h);
            $(".managLink").hide();
            $("#globalMask").remove();
            if (window.localStorage) {
                localStorage.setItem("urlTemp_manage", $.toJSON(i))
            } else {
                Cookie.set("urlTemp_manage", $.toJSON(i))
            }
            if (SIDU) {
                i = $.toJSON(i);
                i = encodeURIComponent(i);
                $.ajax({
                    url: local + "fav/index.php?action=save",
                    type: "post",
                    data: {
                        data: i
                    },
                    success: function(k) {}
                })
            }
        },
        mouseover: function() {
            if (atxt) {
                var h = $(this).attr("rel");
                $(".mtop span").append("<i>" + h + "</i>")
            }
        },
        mouseout: function() {
            $(".mtop span").find("i").remove()
        }
    });
    $("#reset").click(function() {
        var h = '<div class="useAlert"><div class="useTitle"><h5>\u63d0\u793a</h5><a href="javascript:;"></a></div><p class="umsg"><i></i><em>\u662f\u5426\u8981\u6062\u590d\u4e3a\u9ed8\u8ba4\u7f51\u5740?</em></p><div class="useSelt"><a href="javascript:;" id="rc">\u786e \u5b9a</a> <a href="javascript:;" class="c">\u53d6 \u6d88</a></div></div>';
        $(".managLink").append(h)
    });
    $("#rc").live("click",
    function() {
        if (window.localStorage) {
            var i = $.evalJSON(localStorage.getItem("urlTemp"))
        } else {
            var i = $.evalJSON(Cookie.get("urlTemp"))
        }
        var j = "",
        h = "";
        $(i).each(function(l, k) {
            if (k.style) {
                j += '<li data-id="' + k.id + '"><a href="' + k.href + '" class="' + k.style + '">' + k.title + "</a></li>";
                h += '<li data-id="' + k.id + '" data-url="' + k.href + '" data-style="' + k.style + '" dragobj="0" selectable="true" group="0"><span>' + k.title + '</span><a class="edit" title="\u7f16\u8f91"></a><a class="cancel" title="\u5220\u9664"></a></li>'
            } else {
                j += '<li data-id="' + k.id + '"><a href="' + k.href + '">' + k.title + "</a></li>";
                h += '<li data-id="' + k.id + '" data-url="' + k.href + '" dragobj="0" selectable="true" group="0"><span>' + k.title + '</span><a class="edit" title="\u7f16\u8f91"></a><a class="cancel" title="\u5220\u9664"></a></li>'
            }
        });
        j += '<li class="add"></li>';
        $("#use_url").html(j);
        $(".argulis").html(h);
        $(".useAlert").remove();
        $("#reset").css("visibility", "hidden");
        atxt = false;
        $(".ucom li").removeClass("added");
        if (window.localStorage) {
            localStorage.removeItem("urlTemp_manage")
        } else {
            Cookie.clear("urlTemp_manage")
        }
    });
    $("#openLogin").live("click",
    function() {
        $(".useAlert").remove();
        $(".managLink").hide();
        $(".master").show();
        $("input#userID").focus();
        d = false;
        return false
    });
    $(".master").click(function() {
        $(".errorMSG").remove()
    });
    $(".useSelt a.c, .useTitle a").live("click",
    function() {
        $(".useAlert").remove()
    });
    $(window).keydown(function(h) {
        var h = h || window.event;
        if (h.keyCode == 27) {
            $(".managLink").hide();
            $("#globalMask").remove();
            $(".master").hide()
        }
        if (h.keyCode == 13) {
            if (d) {
                e()
            }
        }
    });
    function e() {
        var l = $.trim($("#userPSW").val()),
        j = $.trim($("#userID").val()),
        m = $("#autoLogin").is(":checked") ? 1 : 0,
        k = common.uniqid();
        var h = {
            "login[ssoent]": "A1",
            "login[version]": "2.0",
            "login[ssoext]": k,
            "login[ssoln]": j,
            "login[ssopw]": common.sha1_pwd(l, j, k),
            "login[ssovcode]": k,
            "login[time]": m,
            "goto": local + "fav/login.php?goto116=" + encodeURIComponent(local)
        };
        var i;
        $.ajax({
            url: "https://passport.115.com/?ct=login&ac=ajax&channel=116&is_ssl=1",
            type: "get",
            data: h,
            dataType: "jsonp",
            cache: "false",
            jsonp: "callback",
            beforeSend: function() {
                $("#userLOGIN").addClass("lo").empty()
            },
            success: function(n) {
                $(".errorMSG").remove();
                $("input.fo").removeClass("error");
                $("#userLOGIN").removeClass("lo").html("\u767b \u5f55");
                state = n.state;
                gourl = n["goto"];
                if (state == true) {
                    canAddurl = true;
                    $.ajax({
                        url: gourl,
                        type: "post",
                        success: function(o) {
                            $(".master").hide();
                            location.reload()
                        },
                        error: function() {}
                    })
                } else {
                    err_name = n.err_name;
                    switch (err_name) {
                    case "account":
                        $("#userID").addClass("error").focus();
                        i = '<div class="errorMSG"><em></em>' + n.err_msg + "</div>";
                        $(".logform").append(i);
                        break;
                    case "passwd":
                        $("#userPSW").addClass("error").focus();
                        i = '<div class="errorMSG ePSW"><em></em>' + n.err_msg + "</div>";
                        $(".logform").append(i);
                        break
                    }
                }
            },
            error: function() {
                alert("\u7f51\u7edc\u5f02\u5e38\uff0c\u8bf7\u7a0d\u540e\u518d\u8bd5\u3002")
            }
        })
    }
    $("#userLOGIN").click(function() {
        e()
    });
    $("#logout").live("click",
    function() {
        var h = local + "fav/login.php?action=logout&goto=" + encodeURIComponent(local);
        $(this).attr("href", h);
        Cookie.clear("SID");
        Cookie.clear("SIDU");
        canAddurl = false;
        location.reload()
    });
    $(".socialLogin a").click(function() {
        var h = $(this).attr("rel");
        var i = "http://passport.115.com/?ct=open_login&t=" + h + "&channel=116&goto=" + local + "fav/login.php?goto116=" + local;
        $(this).attr("href", i)
    })
});
var mouseOffset = null;
var iMouseDown = false;
var lMouseState = false;
var iMouseMove = false;
var dragObject = null;
var DragDrops = [];
var curTarget = null;
var lastTarget = null;
var dragHelper = null;
var tempDiv = null;
var rootParent = null;
var rootSibling = null;
Number.prototype.NaN0 = function() {
    return isNaN(this) ? 0 : this
};
function CreateDragContainer() {
    var a = DragDrops.length;
    DragDrops[a] = [];
    for (var d = 0; d < arguments.length; d++) {
        var c = arguments[d];
        DragDrops[a].push(c);
        c.setAttribute("DropObj", a);
        makeSelectable(c);
        for (var b = 0; b < c.childNodes.length; b++) {
            if (c.childNodes[b].nodeName == "#text") {
                continue
            }
            if ($(c.childNodes[b]).hasClass("DeagBoxItemWrap")) {
                $(c.childNodes[b]).children().each(function() {
                    this.setAttribute("DragObj", a)
                })
            } else {
                c.childNodes[b].setAttribute("DragObj", a)
            }
        }
    }
}
function getPosition(c) {
    var b = 0;
    var a = 0;
    while (c.offsetParent) {
        b += c.offsetLeft + (c.currentStyle ? (parseInt(c.currentStyle.borderLeftWidth)).NaN0() : 0);
        a += c.offsetTop + (c.currentStyle ? (parseInt(c.currentStyle.borderTopWidth)).NaN0() : 0);
        c = c.offsetParent
    }
    b += c.offsetLeft + (c.currentStyle ? (parseInt(c.currentStyle.borderLeftWidth)).NaN0() : 0);
    a += c.offsetTop + (c.currentStyle ? (parseInt(c.currentStyle.borderTopWidth)).NaN0() : 0);
    return {
        x: b,
        y: a
    }
}
function mouseCoords(a) {
    if (a.pageX || a.pageY) {
        return {
            x: a.pageX,
            y: a.pageY
        }
    }
    return {
        x: a.clientX + document.body.scrollLeft - document.body.clientLeft,
        y: a.clientY + document.body.scrollTop - document.body.clientTop
    }
}
function getMouseOffset(d, c) {
    c = c || window.event;
    var b = getPosition(d);
    var a = mouseCoords(c);
    if ($(d.parentNode).hasClass("DeagBoxItemWrap")) {
        return {
            x: a.x - b.x,
            y: a.y - b.y + d.parentNode.parentNode.scrollTop
        }
    } else {
        return {
            x: a.x - b.x,
            y: a.y - b.y + d.parentNode.scrollTop
        }
    }
}
function mouseMove(ev) {
    ev = ev || window.event;
    var target = ev.target || ev.srcElement;
    target = changeTarget(target);
    var mousePos = mouseCoords(ev);
    if (typeof mouseMoveEvent != "undefined") {
        mouseMoveEvent(ev, mousePos)
    }
    if (lastTarget && (target !== lastTarget)) {}
    if (target.getAttribute) {
        var dragObj = target.getAttribute("DragObj")
    } else {
        var dragObj = null
    }
    if (dragObj != null) {
        if (iMouseDown && !lMouseState) {
            iMouseMove = true;
            if (target.getAttribute("selectAble")) {
                if ($.inArray(target, selectedElArray) != -1) {} else {
                    $.each(selectedElArray,
                    function(i, n) {
                        $(n).removeClass($(n).attr("overclass"))
                    });
                    selectedElArray = [];
                    selectedElArray.push(target);
                    $(target).addClass($(target).attr("overclass"))
                }
            }
            selectedElArrayClone = [];
            $.each(selectedElArray,
            function(i, n) {
                if (n.getAttribute("selectable") == "true") {
                    var _nodeCache = n.cloneNode(true);
                    _nodeCache.style.visibility = "hidden";
                    selectedElArrayClone.push(_nodeCache)
                }
            });
            curTarget = target;
            rootParent = curTarget.parentNode;
            rootSibling = curTarget.nextSibling;
            if ($(rootParent).hasClass("DeagBoxItemWrap")) {
                rootParent = rootParent.parentNode
            }
            mouseOffset = getMouseOffset(target, ev);
            for (var i = dragHelper.childNodes.length - 1; i >= 0; i--) {
                dragHelper.removeChild(dragHelper.childNodes[i])
            }
            $.each(selectedElArray,
            function(i, n) {
                if (n.getAttribute("selectable") == "true") {
                    dragHelper.appendChild(n.cloneNode(true))
                }
            });
            dragHelper.style.display = "block";
            try {
                dragHelper.firstChild.removeAttribute("DragObj");
                dragHelper.firstChild.style.margin = "0"
            } catch(e) {}
            var dragConts = DragDrops[dragObj];
            $.each(selectedElArray,
            function(i, n) {
                n.setAttribute("startWidth", parseInt(n.offsetWidth));
                n.setAttribute("startHeight", parseInt(n.offsetHeight));
                n.parentNode.appendChild(n);
                n.style.visibility = "hidden"
            });
            for (var i = 0; i < dragConts.length; i++) {
                with(dragConts[i]) {
                    var pos = getPosition(dragConts[i]);
                    setAttribute("startWidth", parseInt(offsetWidth));
                    setAttribute("startHeight", parseInt(offsetHeight));
                    setAttribute("startLeft", pos.x);
                    setAttribute("startTop", pos.y)
                }
                for (var j = 0; j < dragConts[i].childNodes.length; j++) {
                    with(dragConts[i].childNodes[j]) {
                        if ((nodeName == "#text") || (dragConts[i].childNodes[j] == curTarget)) {
                            continue
                        }
                        var pos = getPosition(dragConts[i].childNodes[j]);
                        setAttribute("startWidth", parseInt(offsetWidth));
                        setAttribute("startHeight", parseInt(offsetHeight));
                        setAttribute("startLeft", pos.x);
                        setAttribute("startTop", pos.y)
                    }
                }
            }
        } else {
            if (!iMouseDown && lMouseState) {
                if (selectedElArray.length > 0) {
                    $.each(selectedElArray,
                    function(i, n) {
                        try {
                            var _group = $(n).parent().get(0).getAttribute("groupMark");
                            if (_group) {
                                n.setAttribute("group", _group)
                            }
                        } catch(e) {}
                    })
                }
            }
        }
    }
    if (curTarget) {
        dragHelper.style.top = mousePos.y - mouseOffset.y + "px";
        dragHelper.style.left = mousePos.x - mouseOffset.x + "px";
        var dragConts = DragDrops[curTarget.getAttribute("DragObj")];
        var activeCont = null;
        var xPos = mousePos.x - mouseOffset.x + (parseInt(curTarget.getAttribute("startWidth")) / 2);
        var yPos = mousePos.y - mouseOffset.y + (parseInt(curTarget.getAttribute("startHeight")) / 2);
        for (var i = 0; i < dragConts.length; i++) {
            with(dragConts[i]) {
                if ((parseInt(getAttribute("startLeft")) < xPos) && (parseInt(getAttribute("startTop")) < yPos) && ((parseInt(getAttribute("startLeft")) + parseInt(getAttribute("startWidth"))) > xPos) && ((parseInt(getAttribute("startTop")) + parseInt(getAttribute("startHeight"))) > yPos)) {
                    activeCont = dragConts[i];
                    break
                }
            }
        }
        if (activeCont && activeCont.getAttribute("undropable") != "false") {
            var beforeNode = null;
            for (var i = activeCont.childNodes.length - 1; i >= 0; i--) {
                with(activeCont.childNodes[i]) {
                    if (nodeName == "#text") {
                        continue
                    }
                    if (curTarget != activeCont.childNodes[i] && ((parseInt(getAttribute("startLeft")) + parseInt(getAttribute("startWidth"))) > xPos) && ((parseInt(getAttribute("startTop")) + parseInt(getAttribute("startHeight"))) > yPos)) {
                        beforeNode = activeCont.childNodes[i]
                    }
                }
            }
            if (beforeNode) {
                if (beforeNode != curTarget.nextSibling) {
                    if (rootParent.getAttribute("undropable") == "false") {
                        $.each(selectedElArrayClone,
                        function(i, n) {
                            activeCont.insertBefore(n, beforeNode)
                        })
                    } else {
                        $.each(selectedElArray,
                        function(i, n) {
                            activeCont.insertBefore(n, beforeNode)
                        })
                    }
                }
            } else {
                if ((curTarget.nextSibling) || (curTarget.parentNode != activeCont)) {
                    if (rootParent.getAttribute("undropable") == "false") {
                        $.each(selectedElArrayClone,
                        function(i, n) {
                            activeCont.insertBefore(n, beforeNode)
                        })
                    } else {
                        $.each(selectedElArray,
                        function(i, n) {
                            activeCont.insertBefore(n, beforeNode)
                        })
                    }
                }
            }
            setTimeout(function() {
                var contPos = getPosition(activeCont);
                activeCont.setAttribute("startWidth", parseInt(activeCont.offsetWidth));
                activeCont.setAttribute("startHeight", parseInt(activeCont.offsetHeight));
                activeCont.setAttribute("startLeft", contPos.x);
                activeCont.setAttribute("startTop", contPos.y)
            },
            5);
            if (curTarget.style.display != "") {
                $.each(selectedElArray,
                function(i, n) {
                    n.style.display = "";
                    n.style.visibility = "hidden"
                })
            }
        } else {}
    }
    lMouseState = iMouseDown;
    lastTarget = target;
    if (dragObject) {
        dragObject.style.position = "absolute";
        dragObject.style.top = mousePos.y - mouseOffset.y;
        dragObject.style.left = mousePos.x - mouseOffset.x
    }
    lMouseState = iMouseDown;
    if (curTarget || dragObject) {
        return false
    }
}
function mouseUp(a) {
    a = a || window.event;
    var c = a.target || a.srcElement;
    if (!iMouseMove && c.getAttribute("selectAble")) {
        var b = c.getAttribute("group");
        if (curSelectedGroup == b) {
            selectOne(c)
        } else {
            curSelectedGroup = b;
            selectOne(c)
        }
    }
    if (curTarget) {
        document.getElementById("reset").style.visibility = "visible";
        atxt = true;
        dragHelper.style.display = "none";
        if (curTarget.style.display == "none") {
            if (rootSibling) {
                rootParent.insertBefore(curTarget, rootSibling)
            } else {
                rootParent.appendChild(curTarget)
            }
        }
        if (rootParent.getAttribute("undropable") == "false" && selectedElArrayClone[0] && selectedElArrayClone[0].parentNode) {
            $.each(selectedElArray,
            function(d, e) {
                e.setAttribute("selectable", "false");
                $(e).removeClass("OverDragBox")
            });
            selectedElArray = selectedElArrayClone;
            $.each(selectedElArray,
            function(d, e) {
                e.style.display = "";
                e.style.visibility = "visible"
            })
        } else {
            $.each(selectedElArray,
            function(d, e) {
                e.style.display = "";
                e.style.visibility = "visible"
            })
        }
    }
    curTarget = null;
    dragObject = null;
    iMouseDown = false;
    iMouseMove = false
}
function mouseDown(a) {
    iMouseMove = false;
    a = a || window.event;
    var b = a.target || a.srcElement;
    iMouseDown = true;
    if (b.getAttribute("DragObj") || b.parentNode.getAttribute("DragObj")) {
        return false
    }
}
document.ondragstart = "return false;";
document.onselectstart = "return false;";
document.onselect = "document.selection.empty();";
document.onmousemove = mouseMove;
document.onmousedown = mouseDown;
document.onmouseup = mouseUp;
var selectedGroup = 0;
var curSelectedGroup = 0;
var selectedElArray = [];
var curSelectContainer = null;

function makeSelectable(b) {
    var c = selectedGroup++;
    b.setAttribute("groupMark", c);
    $(b).hover(function(d) {
        curSelectContainer = this
    },
    function(d) {
        curSelectContainer = null
    });
    for (var a = 0; a < b.childNodes.length; a++) {
        if (b.childNodes[a].nodeName == "#text") {
            continue
        }
        if ($(b.childNodes[a]).hasClass("DeagBoxItemWrap")) {
            $(b.childNodes[a]).children().each(function() {
                this.setAttribute("selectAble", "true");
                this.setAttribute("group", c)
            })
        } else {
            b.childNodes[a].setAttribute("selectAble", "true");
            b.childNodes[a].setAttribute("group", c)
        }
    }
}
function selectOne(a) {
    $.each(selectedElArray,
    function(b, c) {
        $(c).removeClass($(c).attr("overclass"))
    });
    selectedElArray = [];
    selectedElArray.push(a);
    $(a).addClass($(a).attr("overclass"))
}
$(function() {
    CreateDragContainer(document.getElementById("DragContainer"));
    dragHelper = document.createElement("div");
    dragHelper.className = "dragging";
    dragHelper.style.cssText = "position:absolute;display:none;";
    document.body.appendChild(dragHelper)
});
function changeTarget(a) {
    if (a.parentNode.tagName == "LI" && a.tagName == "SPAN") {
        return a.parentNode
    } else {
        return a
    }
}
function updataDragPos() {
    var dragConts = DragDrops["0"];
    for (var i = 0; i < dragConts.length; i++) {
        with(dragConts[i]) {
            var pos = getPosition(dragConts[i]);
            setAttribute("startWidth", parseInt(offsetWidth));
            setAttribute("startHeight", Math.max(parseInt(offsetHeight), 10));
            setAttribute("startLeft", pos.x);
            setAttribute("startTop", pos.y)
        }
        for (var j = 0; j < dragConts[i].childNodes.length; j++) {
            with(dragConts[i].childNodes[j]) {
                if ((nodeName == "#text") || (dragConts[i].childNodes[j] == curTarget)) {
                    continue
                }
                var pos = getPosition(dragConts[i].childNodes[j]);
                setAttribute("startWidth", parseInt(offsetWidth));
                setAttribute("startHeight", Math.max(parseInt(offsetHeight), 10));
                setAttribute("startLeft", pos.x);
                setAttribute("startTop", pos.y)
            }
        }
    }
};
if (typeof common === "undefined") {
    var common = {}
} (function() { (function() {
        var a = common.sha1 = function(l, p) {
            var o = 0;
            var m = 8;
            l = c(l);
            function c(t) {
                var r, s, q, u;
                r = "";
                q = t.length;
                for (s = 0; s < q; s++) {
                    u = t.charCodeAt(s);
                    if ((u >= 1) && (u <= 127)) {
                        r += t.charAt(s)
                    } else {
                        if (u > 2047) {
                            r += String.fromCharCode(224 | ((u >> 12) & 15));
                            r += String.fromCharCode(128 | ((u >> 6) & 63));
                            r += String.fromCharCode(128 | ((u >> 0) & 63))
                        } else {
                            r += String.fromCharCode(192 | ((u >> 6) & 31));
                            r += String.fromCharCode(128 | ((u >> 0) & 63))
                        }
                    }
                }
                return r
            }
            function g(q) {
                return n(d(j(q), q.length * m))
            }
            function k(q) {
                return e(d(j(q), q.length * m))
            }
            function n(s) {
                var r = o ? "0123456789ABCDEF": "0123456789abcdef";
                var t = "";
                for (var q = 0; q < s.length * 4; q++) {
                    t += r.charAt((s[q >> 2] >> ((3 - q % 4) * 8 + 4)) & 15) + r.charAt((s[q >> 2] >> ((3 - q % 4) * 8)) & 15)
                }
                return t
            }
            function e(s) {
                var t = "";
                var q = (1 << m) - 1;
                for (var r = 0; r < s.length * 32; r += m) {
                    t += String.fromCharCode((s[r >> 5] >>> (32 - m - r % 32)) & q)
                }
                return t
            }
            function j(t) {
                var s = Array();
                var q = (1 << m) - 1;
                for (var r = 0; r < t.length * m; r += m) {
                    s[r >> 5] |= (t.charCodeAt(r / m) & q) << (32 - m - r % 32)
                }
                return s
            }
            function i(q, t) {
                var s = (q & 65535) + (t & 65535);
                var r = (q >> 16) + (t >> 16) + (s >> 16);
                return (r << 16) | (s & 65535)
            }
            function h(q, r) {
                return (q << r) | (q >>> (32 - r))
            }
            function b(r, q, u, s) {
                if (r < 20) {
                    return (q & u) | ((~q) & s)
                }
                if (r < 40) {
                    return q ^ u ^ s
                }
                if (r < 60) {
                    return (q & u) | (q & s) | (u & s)
                }
                return q ^ u ^ s
            }
            function f(q) {
                return (q < 20) ? 1518500249 : (q < 40) ? 1859775393 : (q < 60) ? -1894007588 : -899497514
            }
            function d(G, A) {
                G[A >> 5] |= 128 << (24 - A % 32);
                G[((A + 64 >> 9) << 4) + 15] = A;
                var H = Array(80);
                var F = 1732584193;
                var E = -271733879;
                var D = -1732584194;
                var C = 271733878;
                var B = -1009589776;
                for (var v = 0; v < G.length; v += 16) {
                    var z = F;
                    var y = E;
                    var u = D;
                    var s = C;
                    var q = B;
                    for (var r = 0; r < 80; r++) {
                        if (r < 16) {
                            H[r] = G[v + r]
                        } else {
                            H[r] = h(H[r - 3] ^ H[r - 8] ^ H[r - 14] ^ H[r - 16], 1)
                        }
                        var I = i(i(h(F, 5), b(r, E, D, C)), i(i(B, H[r]), f(r)));
                        B = C;
                        C = D;
                        D = h(E, 30);
                        E = F;
                        F = I
                    }
                    F = i(F, z);
                    E = i(E, y);
                    D = i(D, u);
                    C = i(C, s);
                    B = i(B, q)
                }
                return Array(F, E, D, C, B)
            }
            if (p == true) {
                return k(l)
            } else {
                return g(l)
            }
        };
        common.sha1_pwd = function(c, b, d) {
            return a(a(a(c) + a(b)) + d.toUpperCase())
        }
    } ()); (function() {
        common.uniqid = function(d, c) {
            if (typeof d == "undefined") {
                d = ""
            }
            var b;
            var a = function(e, f) {
                e = parseInt(e, 10).toString(16);
                if (f < e.length) {
                    return e.slice(e.length - f)
                }
                if (f > e.length) {
                    return Array(1 + (f - e.length)).join("0") + e
                }
                return e
            };
            if (!this.php_js) {
                this.php_js = {}
            }
            if (!this.php_js.uniqidSeed) {
                this.php_js.uniqidSeed = Math.floor(Math.random() * 123456789)
            }
            this.php_js.uniqidSeed++;
            b = d;
            b += a(parseInt(new Date().getTime() / 1000, 10), 8);
            b += a(this.php_js.uniqidSeed, 5);
            if (c) {
                b += (Math.random() * 10).toFixed(8).toString()
            }
            return b
        }
    } ())
} ());