/* =====================================================================
   bieudo.js – Vẽ biểu đồ cột và biểu đồ tròn bằng SVG thuần (không cần thư viện)
   BieuDo.cot(idPhanTu, nhan[], giaTri[])
   BieuDo.tron(idPhanTu, nhan[], giaTri[], laDonut)
   ===================================================================== */
(function (global) {
    'use strict';
    var NS = 'http://www.w3.org/2000/svg';
    var MAU = ['#2f5597', '#ed7d31', '#70ad47', '#ffc000', '#5b9bd5', '#a5a5a5', '#9e480e', '#264478', '#636363', '#997300'];

    function tao(ten, thuocTinh, cha) {
        var el = document.createElementNS(NS, ten);
        for (var k in thuocTinh) el.setAttribute(k, thuocTinh[k]);
        if (cha) cha.appendChild(el);
        return el;
    }
    function chu(cha, x, y, noiDung, thuocTinh) {
        var t = tao('text', Object.assign({ x: x, y: y, 'font-size': 11, fill: '#555', 'text-anchor': 'middle' }, thuocTinh || {}), cha);
        t.textContent = noiDung;
        return t;
    }
    function khongCoDuLieu(hop) {
        hop.innerHTML = '<div class="text-center text-muted py-5">Chưa có dữ liệu</div>';
    }
    // Bước chia trục Y là số nguyên "đẹp" (1, 2, 5, 10, 20, 50...)
    function buocChia(max) {
        var tho = Math.max(max / 4, 1);
        var mu = Math.pow(10, Math.floor(Math.log10(tho)));
        var heSo = [1, 2, 5, 10].find(function (b) { return b * mu >= tho; });
        return heSo * mu;
    }

    function cot(id, nhan, giaTri) {
        var hop = document.getElementById(id);
        if (!hop) return;
        hop.innerHTML = '';
        if (!giaTri.length) return khongCoDuLieu(hop);

        var W = 640, H = 280, trai = 40, phai = 10, tren = 20, duoi = 40;
        var svg = tao('svg', { viewBox: '0 0 ' + W + ' ' + H, width: '100%', role: 'img' }, hop);
        var buoc = buocChia(Math.max.apply(null, giaTri));
        var soVach = Math.max(Math.ceil(Math.max.apply(null, giaTri) / buoc), 1);
        var max = buoc * soVach;
        var rongVung = W - trai - phai, caoVung = H - tren - duoi;

        for (var i = 0; i <= soVach; i++) {      // lưới ngang + nhãn trục Y
            var y = tren + caoVung - caoVung * i / soVach;
            tao('line', { x1: trai, x2: W - phai, y1: y, y2: y, stroke: '#e5e5e5' }, svg);
            chu(svg, trai - 6, y + 4, buoc * i, { 'text-anchor': 'end' });
        }
        var o = rongVung / giaTri.length, rong = Math.min(o * 0.6, 40);
        giaTri.forEach(function (v, i) {
            var cao = max ? caoVung * v / max : 0;
            var x = trai + o * i + (o - rong) / 2, y = tren + caoVung - cao;
            var r = tao('rect', { x: x, y: y, width: rong, height: Math.max(cao, 0), rx: 3, fill: MAU[0] }, svg);
            tao('title', {}, r).textContent = nhan[i] + ': ' + v;
            if (v > 0) chu(svg, x + rong / 2, y - 5, v, { fill: '#333', 'font-weight': 'bold' });
            chu(svg, x + rong / 2, H - duoi + 16, nhan[i], { 'font-size': 10 });
        });
    }

    function tron(id, nhan, giaTri, laDonut) {
        var hop = document.getElementById(id);
        if (!hop) return;
        hop.innerHTML = '';
        var tong = giaTri.reduce(function (a, b) { return a + b; }, 0);
        if (!tong) return khongCoDuLieu(hop);

        var R = 90, C = 100;
        var svg = tao('svg', { viewBox: '0 0 200 200', width: '100%', style: 'max-height:220px', role: 'img' }, hop);
        var goc = -Math.PI / 2;
        giaTri.forEach(function (v, i) {
            if (!v) return;
            var mau = MAU[i % MAU.length], phan = v / tong;
            var hinh;
            if (phan >= 0.9999) {
                hinh = tao('circle', { cx: C, cy: C, r: R, fill: mau }, svg);
            } else {
                var g2 = goc + phan * 2 * Math.PI;
                var x1 = C + R * Math.cos(goc), y1 = C + R * Math.sin(goc);
                var x2 = C + R * Math.cos(g2), y2 = C + R * Math.sin(g2);
                hinh = tao('path', {
                    d: 'M' + C + ',' + C + ' L' + x1 + ',' + y1 + ' A' + R + ',' + R + ' 0 ' + (phan > 0.5 ? 1 : 0) + ' 1 ' + x2 + ',' + y2 + ' Z',
                    fill: mau, stroke: '#fff', 'stroke-width': 2
                }, svg);
                goc = g2;
            }
            tao('title', {}, hinh).textContent = nhan[i] + ': ' + v + ' (' + Math.round(phan * 100) + '%)';
        });
        if (laDonut) {
            tao('circle', { cx: C, cy: C, r: R * 0.55, fill: '#fff' }, svg);
            chu(svg, C, C - 2, tong, { 'font-size': 22, 'font-weight': 'bold', fill: '#333' });
            chu(svg, C, C + 16, 'lượt mượn', { 'font-size': 10 });
        }

        var chuGiai = document.createElement('ul');           // chú giải
        chuGiai.className = 'list-unstyled small mt-3 mb-0';
        giaTri.forEach(function (v, i) {
            var li = document.createElement('li');
            li.className = 'd-flex justify-content-between';
            li.innerHTML = '<span><span class="cham-mau" style="background:' + MAU[i % MAU.length] + '"></span></span><span class="fw-semibold"></span>';
            li.firstChild.appendChild(document.createTextNode(' ' + nhan[i]));
            li.lastChild.textContent = v + ' (' + Math.round(v / tong * 100) + '%)';
            chuGiai.appendChild(li);
        });
        hop.appendChild(chuGiai);
    }

    global.BieuDo = { cot: cot, tron: tron };
})(window);
