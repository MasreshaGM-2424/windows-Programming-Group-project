-- Sample data
INSERT INTO medicines (name, category, supplier, price, min_stock) VALUES
('Paracetamol 500mg', 'Painkiller',  'Ethio Pharma', 2.50, 20),
('Amoxicillin 250mg', 'Antibiotic',  'Julphar',      5.00, 15),
('Ibuprofen 400mg',   'Painkiller',  'Ethio Pharma', 3.00, 20);

INSERT INTO batches (medicine_id, batch_no, quantity, expiry_date) VALUES
(1, 'B001', 100, '2027-06-30'),
(2, 'B002', 8,   '2026-12-31'),
(3, 'B003', 50,  '2027-03-15');

-- REPORT 1: daily sales
SELECT * FROM sales WHERE DATE(sale_date) = CURDATE();

-- REPORT 2: low stock
SELECT m.name, IFNULL(SUM(b.quantity),0) AS total, m.min_stock
FROM medicines m
LEFT JOIN batches b ON b.medicine_id = m.id
GROUP BY m.id
HAVING total < m.min_stock;

-- REPORT 3: expiring within 90 days
SELECT m.name, b.batch_no, b.quantity, b.expiry_date
FROM batches b
JOIN medicines m ON m.id = b.medicine_id
WHERE b.quantity > 0
  AND b.expiry_date <= DATE_ADD(CURDATE(), INTERVAL 90 DAY)
ORDER BY b.expiry_date;