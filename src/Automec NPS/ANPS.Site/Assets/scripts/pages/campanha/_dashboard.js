'use strict';
const DashBoardControl = function (JSCore, $) {

    //Se precisar de um controle completo com MTR use controlex

    //const _Templates = window.Templates.DashaBoard;
    //const _Token = JSCore.API.Token;

    const Me = {
        Init: () => {
            Me.BindEvents();
        },
        BindEvents: () => {
            $('#lnkGatilhos').on('click', Me.OnGaltilhosClick);
        },
        ExibirDashBoard: () => {

            Me.ExibirProgressaoAoLongoDoTempo();

        },
        ExibirProgressaoAoLongoDoTempo: () => {

            const GraphData = JSON.parse($('#DadosGrafico').text());

            let NPSVal = GraphData.nps ?? -102;

            let CorNPS = '#ccc';
            let TextoNPS = 'Sem Dados\n-';

            if (NPSVal < 0 && NPSVal >= -101) {
                CorNPS = '#EF4444';
                TextoNPS = `NPS ${GraphData.nps}\nRuim`;
            }
            if (NPSVal >= 0 && NPSVal <= 75) {
                CorNPS = '#ffa500';
                TextoNPS = `NPS ${GraphData.nps}\nNeutro`;
            }
            if (NPSVal > 75) {
                CorNPS = '#059669';
                TextoNPS = `NPS ${GraphData.nps}\nBom`;
            }

            if (NPSVal === -102) NPSVal = -101;

            var BarKeys = ['Completas', 'Parciais', 'Enviados'];

            const Options = {
                tooltip: {},
                title: [
                    {
                        text: 'Visão Numeral',
                        left: '25%',
                        textAlign: 'center'
                    },
                    {
                        text: 'Status NPS',
                        left: '75%',
                        textAlign: 'center'
                    }
                ],
                grid: [
                    {
                        top: 50,
                        width: '50%',
                        left: 10,
                        containLabel: true
                    }
                ],
                xAxis: [
                    {
                        type: 'value',
                        max: GraphData.dados.maximo,
                        splitLine: {
                            show: false
                        }
                    },
                    {
                        type: 'value',
                        max: GraphData.dados.maximo,
                        gridIndex: 0,
                        splitLine: {
                            show: false
                        }
                    }
                ],
                yAxis: [
                    {
                        type: 'category',
                        data: BarKeys,
                        axisLabel: {
                            interval: 0,
                            rotate: 30
                        },
                        splitLine: {
                            show: false
                        }
                    }
                ],
                series: [
                    {
                        type: 'bar',
                        stack: 'chart',
                        z: 3,
                        label: {
                            position: 'right',
                            show: true
                        },
                        data: BarKeys.map(function (key) {
                            return GraphData.dados[key.toLowerCase()];
                        })
                    },
                    {
                        type: 'bar',
                        stack: 'chart',
                        silent: true,
                        xAxisIndex: 1,
                        yAxisIndex: 0,
                        itemStyle: {
                            color: '#eee'
                        },
                        data: Object.keys(GraphData.dados).map(function (key) {
                            return GraphData.maximo - GraphData.dados[key];
                        })
                    },
                    {
                        type: 'gauge',
                        center: ['78%', '65%'],
                        startAngle: 180,
                        endAngle: 0,
                        min: -100,
                        max: 100,
                        splitNumber: 200,
                        itemStyle: {
                            color: CorNPS
                        },
                        progress: {
                            show: true,
                            width: 30,
                            roundCap: true
                        },
                        pointer: {
                            show: false
                        },
                        axisLine: {
                            roundCap: true,
                            lineStyle: {
                                width: 30
                            }
                        },
                        splitLine: {
                            show: false,
                            distance: -30
                        },
                        axisLabel: {
                            distance: -30,
                            color: '#999',
                            fontSize: 16,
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
                            fontSize: 30,
                            lineHeight: 45,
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
                    }
                ]
            };

            const Chart = echarts.init(document.getElementById('ChartProgressao'));
            Chart.setOption(Options);

        },
        OnGaltilhosClick: (e) => {

            e.preventDefault();

            if (e.currentTarget.dataset.edit !== 'true') return;
            JSCore.Popup.Modal.Show('#MdlGatilhos', false);


        }
        //OnEvento: (Evento, Ctx) => {
        //	switch(Evento.toLowerCase()){
        //		case 'nome_evento':	
        //			//Operação
        //			break;
        //	}
        //},
    };

    // Retorno de Objeto
    const _DashaBoard = {
        //OnEvento: Me.OnEvento,
        ExibirDashBoard: Me.ExibirDashBoard

    };

    //MTR.Acoplar(_DashaBoard);	

    Me.Init();

    return _DashaBoard;
}
