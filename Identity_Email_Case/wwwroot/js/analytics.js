document.addEventListener("DOMContentLoaded", function () {

    "use strict";

    // ==========================================
    // READ SERVER DATA
    // ==========================================

    const dataElement =
        document.getElementById("analyticsChartData");

    if (!dataElement) {
        return;
    }

    if (typeof Chart === "undefined") {

        console.error("Chart.js could not be loaded.");

        return;
    }

    let data;

    try {

        data = JSON.parse(dataElement.textContent);

    } catch (error) {

        console.error(
            "Invalid analytics chart data.",
            error
        );

        return;
    }


    // ==========================================
    // DESIGN SYSTEM
    // ==========================================

    const colors = {

        primary: "#3448A5",

        secondary: "#8EA0FD",

        text: "#19213D",

        muted: "#757683",

        border: "#E2E5ED",

        empty: "#EEF0F5",

        white: "#FFFFFF"

    };

    const reducedMotion =
        window.matchMedia(
            "(prefers-reduced-motion: reduce)"
        ).matches;


    Chart.defaults.font.family =
        'Inter, "Segoe UI", Arial, sans-serif';

    Chart.defaults.color =
        colors.muted;


    // ==========================================
    // MESSAGE ACTIVITY CHART
    // ==========================================

    const activityCanvas =
        document.getElementById(
            "messageActivityChart"
        );

    if (activityCanvas) {

        new Chart(activityCanvas, {

            type: "line",

            data: {

                labels: data.labels,

                datasets: [

                    {
                        label: "Received",

                        data: data.received,

                        borderColor: colors.primary,

                        backgroundColor:
                            "rgba(52, 72, 165, 0.08)",

                        borderWidth: 2.5,

                        pointRadius: 4,

                        pointHoverRadius: 6,

                        pointBackgroundColor:
                            colors.white,

                        pointBorderColor:
                            colors.primary,

                        pointBorderWidth: 2,

                        tension: 0.35,

                        fill: true
                    },

                    {
                        label: "Sent",

                        data: data.sent,

                        borderColor:
                            colors.secondary,

                        backgroundColor:
                            "rgba(142, 160, 253, 0.08)",

                        borderWidth: 2.5,

                        pointRadius: 4,

                        pointHoverRadius: 6,

                        pointBackgroundColor:
                            colors.white,

                        pointBorderColor:
                            colors.secondary,

                        pointBorderWidth: 2,

                        tension: 0.35,

                        fill: false
                    }

                ]

            },

            options: {

                responsive: true,

                maintainAspectRatio: false,

                animation: reducedMotion
                    ? false
                    : { duration: 600 },

                interaction: {

                    mode: "index",

                    intersect: false

                },

                plugins: {

                    legend: {

                        display: false

                    },

                    tooltip: {

                        backgroundColor:
                            colors.text,

                        titleColor:
                            colors.white,

                        bodyColor:
                            colors.white,

                        padding: 12,

                        cornerRadius: 8,

                        displayColors: true

                    }

                },

                scales: {

                    x: {

                        grid: {

                            display: false

                        },

                        border: {

                            display: false

                        },

                        ticks: {

                            font: {

                                size: 11

                            }

                        }

                    },

                    y: {

                        beginAtZero: true,

                        suggestedMax: 4,

                        border: {

                            display: false

                        },

                        grid: {

                            color: colors.border

                        },

                        ticks: {

                            precision: 0,

                            font: {

                                size: 11

                            }

                        }

                    }

                }

            }

        });

    }


    // ==========================================
    // READ STATUS CHART
    // ==========================================

    const readStatusCanvas =
        document.getElementById(
            "readStatusChart"
        );

    if (readStatusCanvas) {

        const read =
            Number(data.read) || 0;

        const unread =
            Number(data.unread) || 0;

        const hasMessages =
            read + unread > 0;


        new Chart(readStatusCanvas, {

            type: "doughnut",

            data: {

                labels: hasMessages

                    ? ["Read", "Unread"]

                    : ["No messages"],

                datasets: [

                    {

                        data: hasMessages

                            ? [read, unread]

                            : [1],

                        backgroundColor:
                            hasMessages

                                ? [
                                    colors.primary,
                                    colors.secondary
                                ]

                                : [colors.empty],

                        borderWidth: 0,

                        hoverOffset:
                            hasMessages ? 4 : 0

                    }

                ]

            },

            options: {

                responsive: true,

                maintainAspectRatio: false,

                cutout: "76%",

                animation: reducedMotion

                    ? false

                    : { duration: 600 },

                plugins: {

                    legend: {

                        display: false

                    },

                    tooltip: {

                        enabled: hasMessages,

                        backgroundColor:
                            colors.text,

                        padding: 12,

                        cornerRadius: 8,

                        callbacks: {

                            label: function (context) {

                                const value =
                                    Number(context.raw);

                                const total =
                                    read + unread;

                                const percentage =
                                    total > 0

                                        ? (
                                            value /
                                            total * 100
                                        ).toFixed(1)

                                        : "0";

                                return (
                                    context.label +
                                    ": " +
                                    value +
                                    " (" +
                                    percentage +
                                    "%)"
                                );

                            }

                        }

                    }

                }

            }

        });

    }

});