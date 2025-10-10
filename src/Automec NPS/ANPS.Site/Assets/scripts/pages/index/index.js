'use strict';
const PageIndexControl = function (JSCore, $) {


    //const _Templates = window.Templates.Campanha;

    //const _Token = JSCore.API.Token;


    const Me = {
        Init: () => {
            Me.BindEvents();
            Me.ExibirGrafico();
        },
        BindEvents: () => {

        },
        ExibirGrafico: () => {

            const GraphData = JSON.parse($('#GraphData').text());

            Me.ExibirGraficoLongoTempo(GraphData.historico);
            Me.ExibirGaugeNpsGeral(GraphData.nps);

        },
        ExibirGaugeNpsGeral: (NPS) => {


            let NPSVal = NPS ?? -102;

            let CorNPS = '#ccc';
            let TextoNPS = 'Sem Dados\n-';

            if (NPSVal < 0 && NPSVal >= -101) {
                CorNPS = '#EF4444';
                TextoNPS = `NPS ${NPSVal}\nRuim`;
            }
            if (NPSVal >= 0 && NPSVal <= 75) {
                CorNPS = '#ffa500';
                TextoNPS = `NPS ${NPSVal}\nNeutro`;
            }
            if (NPSVal > 75) {
                CorNPS = '#059669';
                TextoNPS = `NPS ${NPSVal}\nBom`;
            }

            if (NPSVal === -102) NPSVal = -101;

            const Options = {
                series: [{
                    type: 'gauge',
                    center: ['50%', '80%'],
                    startAngle: 180,
                    endAngle: 0,
                    min: -100,
                    max: 100,
                    radius: "100%",
                    splitNumber: 200,
                    itemStyle: {
                        color: CorNPS
                    },
                    progress: {
                        show: true,
                        width: 20,
                        roundCap: true
                    },
                    pointer: {
                        show: false
                    },
                    axisLine: {
                        roundCap: true,
                        lineStyle: {
                            width: 20
                        }
                    },
                    splitLine: {
                        show: false,
                        distance: -20
                    },
                    axisLabel: {
                        distance: -30,
                        color: '#999',
                        fontSize: 12,
                        formatter: (p1, p2) => {
                            if (p1 === -100) return 'Ruim';
                            if (p1 === 0) return 'Neutro';
                            if (p1 === 75) return 'Bom';
                            return '';
                        }
                    },
                    axisTick: {
                        show: false
                    },
                    anchor: {
                        show: false
                    },
                    title: {
                        show: true
                    },
                    detail: {
                        valueAnimation: true,
                        width: '10%',
                        borderRadius: 10,
                        offsetCenter: [0, '-18%'],
                        fontSize: 20,
                        lineHeight: 25,
                        formatter: () => {
                            return TextoNPS;
                        },
                        color: 'inherit'
                    },
                    data: [
                        {
                            value: NPSVal
                        }
                    ]
                }]
            };


            const Chart = echarts.init(document.getElementById('ChartNPSGeral'));
            Chart.setOption(Options);

        },
        ExibirGraficoLongoTempo: (Historico) => {

            const Options = {
                xAxis: {
                    type: 'category',
                    data: Historico.meses
                },
                yAxis: {
                    type: 'value'
                },
                grid: {
                    left: '3%',
                    right: '4%',
                    bottom: '3%',
                    containLabel: true
                },
                tooltip: {
                    trigger: 'axis'
                },
                series: [
                    {
                        data: Historico.dados,
                        type: 'bar',
                        showBackground: true,
                        backgroundStyle: {
                            color: 'rgba(180, 180, 180, 0.2)'
                        }
                    }
                ]
            };

            const Chart = echarts.init(document.getElementById('ChartLongoTempo'));
            Chart.setOption(Options);

        },
    };


    const _PageIndex = {};

    Me.Init();
    return _PageIndex;
}

JSCore.Pronto((JSCore, $) => {
    window.PageIndex = new PageIndexControl(JSCore, $);
});
