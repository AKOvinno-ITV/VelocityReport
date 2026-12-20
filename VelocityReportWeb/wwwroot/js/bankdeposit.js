document.addEventListener("DOMContentLoaded", function () {

    const voucherInput = document.getElementById("voucherNo");
    const searchButton = document.getElementById("btnSearch");
    const exportForm = document.getElementById("ExportForm");
    const exportVoucherNo = document.getElementById("exportVoucherNo");
    const messageBox = document.getElementById("message");
    const preview = document.getElementById("preview");

    // Holds the voucher that is currently shown on screen
    let currentVoucher = null;

    const months = ["Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"];

    // Makes text safe to put inside HTML
    function esc(value) {
        return String(value ?? "")
            .replace(/&/g, "&amp;")
            .replace(/</g, "&lt;")
            .replace(/>/g, "&gt;")
            .replace(/"/g, "&quot;");
    }

    // 10000 -> "10,000.00", 0 or empty -> ""
    function money(value) {
        if (value === null || value === undefined || Number(value) === 0) return "";
        return Number(value).toLocaleString("en-US", { minimumFractionDigits: 2, maximumFractionDigits: 2 });
    }

    // "2026-12-01T00:00:00" -> "01-Dec-2026"
    function formatDate(value) {
        if (!value) return "";
        const d = new Date(value);
        return String(d.getDate()).padStart(2, "0") + "-" + months[d.getMonth()] + "-" + d.getFullYear();
    }

    function showMessage(text, type) {
        messageBox.innerHTML = text
            ? '<div class="alert alert-' + type + ' py-2">' + esc(text) + "</div>"
            : "";
    }

    function infoRow(label, value) {
        return '<div class="row"><div class="col-5 fw-bold">' + esc(label) + '</div>' +
               '<div class="col-7">: ' + esc(value) + "</div></div>";
    }

    function renderVoucher(v) {
        let rows = "";
        v.lines.forEach(function (line) {
            rows += "<tr>" +
                '<td class="fw-bold">' + esc(line.accCode) + "</td>" +
                '<td class="fw-bold">' + esc(line.accDescription) + "</td>" +
                "<td>" + esc(line.unit) + "</td>" +
                '<td class="text-end">' + money(line.qty) + "</td>" +
                '<td class="text-end">' + money(line.rate) + "</td>" +
                '<td class="text-end">' + money(line.drAmount) + "</td>" +
                '<td class="text-end">' + money(line.crAmount) + "</td>" +
                "</tr>";

            if (line.resCode || line.resDescription) {
                rows += '<tr class="small text-muted"><td>' + esc(line.resCode) + "</td>" +
                        '<td colspan="6">' + esc(line.resDescription) + "</td></tr>";
            }
        });

        preview.innerHTML =
            '<h5 class="text-center mb-3">Bank Deposit</h5>' +
            '<div class="row mb-3">' +
              '<div class="col-md-7">' +
                infoRow("Received From", v.receivedFrom) +
                infoRow("Cheque No", v.chequeNo) +
                infoRow("Cheque Date", formatDate(v.chequeDate)) +
                infoRow("Received Bank", v.receivedBank) +
                infoRow("Deposit Bank/Cash", v.depositBank) +
              "</div>" +
              '<div class="col-md-5">' +
                infoRow("Voucher No", v.voucherNo) +
                infoRow("Voucher Date", formatDate(v.voucherDate)) +
                infoRow("Project", v.project) +
                infoRow("Ref. No.", v.refNo) +
              "</div>" +
            "</div>" +
            '<div class="table-responsive"><table class="table table-sm table-bordered mb-2">' +
              '<thead class="table-secondary text-center"><tr>' +
                "<th>Code</th><th>Description</th><th>Unit</th><th>Qty</th><th>Rate</th>" +
                "<th>Dr. Amount</th><th>Cr. Amount</th></tr></thead>" +
              "<tbody>" + rows + "</tbody>" +
              '<tfoot><tr class="fw-bold"><td colspan="5" class="text-end">Total:</td>' +
                '<td class="text-end">' + money(v.totalDr) + "</td>" +
                '<td class="text-end">' + money(v.totalCr) + "</td></tr></tfoot>" +
            "</table></div>" +
            '<div><strong>In Word</strong> : ' + esc(v.amountInWords) + "</div>" +
            '<div><strong>Narration</strong> : ' + esc(v.narration) + "</div>";
    }

    async function searchVoucher() {
        const voucherNo = voucherInput.value.trim();
        showMessage("", "");

        if (!voucherNo) {
            showMessage("Please enter a voucher number.", "warning");
            return;
        }

        try {
            // Calls the page handler OnGetVoucher in BankDeposit.cshtml.cs
            const url = window.location.pathname + "?handler=Voucher&voucherNo=" + encodeURIComponent(voucherNo);
            const response = await fetch(url);
            const result = await response.json();

            if (!result.success || !result.data) {
                currentVoucher = null;
                preview.innerHTML = '<span class="text-muted">No voucher to show.</span>';
                showMessage(result.message || "Voucher not found.", "warning");
                return;
            }

            currentVoucher = result.data;
            renderVoucher(currentVoucher);
        } catch (error) {
            currentVoucher = null;
            showMessage("Something went wrong while loading the voucher.", "danger");
        }
    }

    searchButton.addEventListener("click", searchVoucher);

    voucherInput.addEventListener("keydown", function (e) {
        if (e.key === "Enter") {
            e.preventDefault();
            searchVoucher();
        }
    });

    // Before the export form is sent, put the searched voucher number into the hidden field
    exportForm.addEventListener("submit", function (e) {
        if (!currentVoucher) {
            e.preventDefault();
            showMessage("Search a voucher first, then export.", "warning");
            return;
        }
        exportVoucherNo.value = currentVoucher.voucherNo;
    });

    // Load the default voucher when the page opens
    if (voucherInput.value.trim()) {
        searchVoucher();
    }
});
