window.OrcaFacilTutorial = {
    _handler: null,
    _timer: null,
    _ref: null,

    localizar: function (alvo) {
        var self = this;
        var limite = Date.now() + 2000;
        return new Promise(function (resolve) {
            (function tentar() {
                var ret = self.medir(alvo);
                if (ret) {
                    var el = document.querySelector(self._seletor(alvo));
                    if (el && el.scrollIntoView)
                        el.scrollIntoView({ block: "center", inline: "nearest" });
                    requestAnimationFrame(function () {
                        requestAnimationFrame(function () {
                            resolve(self.medir(alvo));
                        });
                    });
                    return;
                }
                if (Date.now() >= limite) {
                    resolve(null);
                    return;
                }
                setTimeout(tentar, 50);
            })();
        });
    },

    medir: function (alvo) {
        if (!alvo)
            return null;
        var el = document.querySelector(this._seletor(alvo));
        if (!el || !el.getBoundingClientRect)
            return null;
        var r = el.getBoundingClientRect();
        if (r.width <= 0 || r.height <= 0)
            return null;
        if (r.bottom <= 0 || r.right <= 0 || r.top >= window.innerHeight || r.left >= window.innerWidth)
            return null;
        return {
            top: r.top,
            left: r.left,
            width: r.width,
            height: r.height,
            vw: window.innerWidth,
            vh: window.innerHeight
        };
    },

    observar: function (ref) {
        this.parar();
        var self = this;
        this._ref = ref;
        this._handler = function () {
            clearTimeout(self._timer);
            self._timer = setTimeout(function () {
                if (self._ref)
                    self._ref.invokeMethodAsync("Reposicionar");
            }, 80);
        };
        window.addEventListener("resize", this._handler);
        window.addEventListener("scroll", this._handler, true);
    },

    parar: function () {
        if (this._handler) {
            window.removeEventListener("resize", this._handler);
            window.removeEventListener("scroll", this._handler, true);
            this._handler = null;
        }
        clearTimeout(this._timer);
        this._timer = null;
        this._ref = null;
    },

    _seletor: function (alvo) {
        return '[data-tour="' + String(alvo).replace(/"/g, "") + '"]';
    }
};
