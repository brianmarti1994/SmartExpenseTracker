window.chartInterop = {
    renderPie: (canvasId, labels, values) => {
        const ctx = document.getElementById(canvasId);
        if (!ctx) return;

        // destroy existing
        if (ctx._chart) ctx._chart.destroy();

        ctx._chart = new Chart(ctx, {
            type: 'pie',
            data: {
                labels: labels,
                datasets: [{ data: values }]
            }
        });
    }
};
