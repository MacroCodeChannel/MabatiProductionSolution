if (document.querySelector('#production-chart') && window.Highcharts) {
    var shiftHours = ['06:00', '07:00', '08:00', '09:00', '10:00', '11:00', '12:00', '13:00'];
    Highcharts.chart('production-chart', {
        chart: { type: 'column', animation: false },
        title: { text: null },
        xAxis: { categories: shiftHours },
        yAxis: { min: 0, title: { text: 'Sheets per hour' }, plotLines: [{ value: 120, color: '#d88723', width: 2, dashStyle: 'Dash', label: { text: 'Target: 120' } }] },
        legend: { enabled: false },
        series: [{ name: 'Sheets', data: [112, 124, 130, 128, 136, 132, 126, 136], color: '#008cff' }]
    });
    Highcharts.chart('line-status-chart', {
        chart: { type: 'pie', animation: false },
        title: { text: null },
        plotOptions: { pie: { innerSize: '65%', showInLegend: true, dataLabels: { enabled: false } } },
        series: [{ name: 'Lines', data: [{ name: 'Running', y: 3, color: '#15ca20' }, { name: 'Paused', y: 1, color: '#ffc107' }] }]
    });
    Highcharts.chart('oee-chart', {
        chart: { type: 'line', animation: false },
        title: { text: null },
        xAxis: { categories: shiftHours },
        yAxis: { min: 0, max: 100, title: { text: 'OEE (%)' }, plotLines: [{ value: 85, color: '#d88723', width: 2, dashStyle: 'Dash', label: { text: 'Target: 85%' } }] },
        legend: { enabled: false },
        series: [{ name: 'OEE (%)', data: [73, 74.2, 75.4, 76.1, 77.4, 78, 78.4, 78.6], color: '#00b09b' }]
    });
    Highcharts.chart('scrap-chart', {
        chart: { type: 'line', animation: false },
        title: { text: null },
        xAxis: { categories: shiftHours },
        yAxis: { min: 0, title: { text: 'Scrap rate (%)' }, plotLines: [{ value: 2.5, color: '#d88723', width: 2, dashStyle: 'Dash', label: { text: 'Target: 2.5%' } }] },
        legend: { enabled: false },
        series: [{ name: 'Scrap rate (%)', data: [2.4, 2.5, 2.7, 2.5, 2.8, 2.9, 3, 3.2], color: '#e65c4f' }]
    });
    Highcharts.chart('oee-gauge', {
        chart: { type: 'solidgauge', animation: false },
        title: { text: null },
        pane: { center: ['50%', '70%'], size: '100%', startAngle: -90, endAngle: 90, background: { backgroundColor: '#e9ecef', innerRadius: '60%', outerRadius: '100%', shape: 'arc' } },
        yAxis: { min: 0, max: 100, lineWidth: 0, tickPositions: [], title: { text: null }, stops: [[0, '#e65c4f'], [0.6, '#d88723'], [0.85, '#00a172']] },
        tooltip: { valueSuffix: '%' },
        plotOptions: { solidgauge: { dataLabels: { borderWidth: 0, y: 0, format: '{y:.1f}%' } } },
        series: [{ name: 'OEE', data: [78.6] }],
        accessibility: { description: 'Sample overall equipment effectiveness is 78.6 percent; target is 85 percent.' }
    });
    Highcharts.chart('line-output-chart', {
        chart: { type: 'bar', animation: false },
        title: { text: null },
        xAxis: { categories: ['Corrugation', 'Box profile', 'Cutting', 'Roll forming'], title: { text: null } },
        yAxis: { min: 0, title: { text: 'Sheets' } },
        legend: { enabled: false },
        plotOptions: { bar: { dataLabels: { enabled: true } } },
        series: [{ name: 'Sheets', data: [412, 356, 256, 0], color: '#008cff' }],
        accessibility: { description: 'Sample output in sheets by production line for the current shift.' }
    });
}

document.querySelectorAll('.metric-chart').forEach(function (canvas) {
    function renderChart() {
        var values = canvas.dataset.values.split(',').map(Number);
        new Chart(canvas, {
            type: 'bar',
            data: { labels: values.map(function (_, index) { return index + 1; }), datasets: [{ data: values, backgroundColor: 'rgba(255,255,255,.7)', borderWidth: 0 }] },
            options: { animation: { duration: 0 }, maintainAspectRatio: false, legend: { display: false }, tooltips: { enabled: false }, scales: { xAxes: [{ display: false }], yAxes: [{ display: false, ticks: { beginAtZero: true } }] } }
        });
    }
    var details = canvas.closest('details');
    if (details) {
        details.addEventListener('toggle', function () {
            if (details.open && !canvas.dataset.rendered) {
                renderChart();
                canvas.dataset.rendered = 'true';
            }
        });
    } else {
        renderChart();
    }
});

var wrapper = document.querySelector('.wrapper');
var mobileToggle = document.querySelector('.mobile-toggle-menu');
var sidebarToggle = document.querySelector('.toggle-icon');
function setNavigation(expanded) {
    wrapper.classList.toggle('toggled', expanded);
    mobileToggle.setAttribute('aria-expanded', String(expanded));
    sidebarToggle.setAttribute('aria-expanded', String(window.innerWidth < 1025 ? expanded : !expanded));
}
mobileToggle.addEventListener('click', function () { setNavigation(!wrapper.classList.contains('toggled')); });
sidebarToggle.addEventListener('click', function () { setNavigation(!wrapper.classList.contains('toggled')); });
document.querySelector('.overlay').addEventListener('click', function () { setNavigation(false); });
document.querySelectorAll('.metismenu a').forEach(function (link) {
    link.addEventListener('click', function () { if (window.innerWidth < 1025) setNavigation(false); });
});