const API_BASE_URL = 'http://localhost:5000/api';

function showMessage(elementId, text, type) {
    const el = document.getElementById(elementId);
    el.textContent = text;
    el.className = `message ${type}`;
    el.classList.remove('hidden');
    setTimeout(() => el.classList.add('hidden'), 5000);
}

function showLoading(show) {
    const el = document.getElementById('loading');
    if (show) el.classList.remove('hidden');
    else el.classList.add('hidden');
}

async function runPayroll() {
    const month = document.getElementById('month').value;
    const year = document.getElementById('year').value;

    showLoading(true);
    document.getElementById('message').classList.add('hidden');

    try {
        const response = await fetch(`${API_BASE_URL}/payroll/run`, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ month: parseInt(month), year: parseInt(year) })
        });

        const data = await response.json();

        if (response.status === 201) {
            showMessage('message', `Payroll run successful! Processed ${data.data.totalEmployees} employees.`, 'success');
            // Auto-load the results
            document.getElementById('viewMonth').value = month;
            document.getElementById('viewYear').value = year;
            viewPayroll();
        } else if (response.status === 409) {
            showMessage('message', data.message || 'Payroll already exists for this month.', 'warning');
        } else if (response.status === 400) {
            showMessage('message', data.message || 'Invalid request.', 'error');
        } else {
            showMessage('message', data.message || 'An error occurred.', 'error');
        }
    } catch (error) {
        showMessage('message', 'Failed to connect to API. Is the backend running?', 'error');
        console.error(error);
    } finally {
        showLoading(false);
    }
}

async function viewPayroll() {
    const month = document.getElementById('viewMonth').value;
    const year = document.getElementById('viewYear').value;

    const summaryEl = document.getElementById('payrollSummary');
    const tableContainer = document.getElementById('payrollTableContainer');
    const tbody = document.getElementById('payrollTableBody');

    try {
        const response = await fetch(`${API_BASE_URL}/payroll/${month}/${year}`);
        const data = await response.json();

        if (response.status === 404) {
            summaryEl.classList.add('hidden');
            tableContainer.classList.add('hidden');
            showMessage('message', `No payroll run found for ${month}/${year}.`, 'warning');
            return;
        }

        if (!data.success) {
            showMessage('message', data.message, 'error');
            return;
        }

        const run = data.data;

        // Render summary
        summaryEl.innerHTML = `
            <h3>Payroll Summary - ${getMonthName(run.month)} ${run.year}</h3>
            <div class="summary-grid">
                <div class="summary-item">
                    <span class="label">Total Employees</span>
                    <span class="value">${run.totalEmployees}</span>
                </div>
                <div class="summary-item">
                    <span class="label">Total Gross Pay</span>
                    <span class="value">₹${formatCurrency(run.totalGrossPay)}</span>
                </div>
                <div class="summary-item">
                    <span class="label">Total Net Pay</span>
                    <span class="value">₹${formatCurrency(run.totalNetPay)}</span>
                </div>
                <div class="summary-item">
                    <span class="label">Run Date</span>
                    <span class="value">${new Date(run.runDate).toLocaleDateString()}</span>
                </div>
            </div>
        `;
        summaryEl.classList.remove('hidden');

        // Render table
        tbody.innerHTML = run.payslips.map(p => `
            <tr>
                <td>${p.employeeId}</td>
                <td>${p.employeeName}</td>
                <td class="amount">₹${formatCurrency(p.basicSalary)}</td>
                <td>${p.workingDays}</td>
                <td>${p.daysPresent}</td>
                <td class="amount">₹${formatCurrency(p.grossPay)}</td>
                <td class="amount">₹${formatCurrency(p.pfDeduction)}</td>
                <td class="amount">₹${formatCurrency(p.professionalTax)}</td>
                <td class="amount"><strong>₹${formatCurrency(p.netPay)}</strong></td>
                <td><button onclick="viewPayslip(${run.runId}, ${p.employeeId})">View Slip</button></td>
            </tr>
        `).join('');

        tableContainer.classList.remove('hidden');

    } catch (error) {
        showMessage('message', 'Failed to load payroll data.', 'error');
        console.error(error);
    }
}

async function viewPayslip(runId, employeeId) {
    const section = document.getElementById('payslipSection');
    const content = document.getElementById('payslipContent');

    try {
        const response = await fetch(`${API_BASE_URL}/payroll/${runId}/slip/${employeeId}`);
        const data = await response.json();

        if (!data.success || !data.data) {
            showMessage('message', 'Payslip not found.', 'error');
            return;
        }

        const p = data.data;

        content.innerHTML = `
            <div class="payslip-header">
                <h3>SALARY SLIP</h3>
                <p>${getMonthName(p.month)} ${p.year}</p>
            </div>
            <div class="payslip-details">
                <div>
                    <div class="payslip-row">
                        <span class="label">Employee Name</span>
                        <span class="value">${p.employeeName}</span>
                    </div>
                    <div class="payslip-row">
                        <span class="label">Employee ID</span>
                        <span class="value">${p.employeeId}</span>
                    </div>
                    <div class="payslip-row">
                        <span class="label">Department</span>
                        <span class="value">${p.departmentName}</span>
                    </div>
                </div>
                <div>
                    <div class="payslip-row">
                        <span class="label">Basic Salary</span>
                        <span class="value">₹${formatCurrency(p.basicSalary)}</span>
                    </div>
                    <div class="payslip-row">
                        <span class="label">Working Days</span>
                        <span class="value">${p.workingDays}</span>
                    </div>
                    <div class="payslip-row">
                        <span class="label">Days Present</span>
                        <span class="value">${p.daysPresent}</span>
                    </div>
                </div>
            </div>
            <div class="payslip-totals">
                <div class="payslip-row">
                    <span class="label">Gross Pay</span>
                    <span class="value">₹${formatCurrency(p.grossPay)}</span>
                </div>
                <div class="payslip-row">
                    <span class="label">PF Deduction (12%)</span>
                    <span class="value">-₹${formatCurrency(p.pfDeduction)}</span>
                </div>
                <div class="payslip-row">
                    <span class="label">Professional Tax</span>
                    <span class="value">-₹${formatCurrency(p.professionalTax)}</span>
                </div>
                <div class="payslip-row net-pay">
                    <span class="label">NET PAY</span>
                    <span class="value">₹${formatCurrency(p.netPay)}</span>
                </div>
            </div>
            <p style="text-align:center; margin-top:20px; color:#666; font-size:0.9rem;">
                Run Date: ${new Date(p.runDate).toLocaleDateString()}
            </p>
        `;

        section.classList.remove('hidden');
        section.scrollIntoView({ behavior: 'smooth' });

    } catch (error) {
        showMessage('message', 'Failed to load payslip.', 'error');
        console.error(error);
    }
}

function closePayslip() {
    document.getElementById('payslipSection').classList.add('hidden');
}

function printPayslip() {
    window.print();
}

function getMonthName(month) {
    const names = ['January','February','March','April','May','June',
                   'July','August','September','October','November','December'];
    return names[month - 1];
}

function formatCurrency(value) {
    return parseFloat(value).toLocaleString('en-IN', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
}

// Load employees on page load (optional display)
document.addEventListener('DOMContentLoaded', async () => {
    try {
        const response = await fetch(`${API_BASE_URL}/employees`);
        if (response.ok) {
            console.log('Employees API is reachable');
        }
    } catch (e) {
        console.warn('Backend not reachable yet. Make sure API is running on port 5000.');
    }
});
