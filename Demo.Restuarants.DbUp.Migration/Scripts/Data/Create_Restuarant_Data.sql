INSERT INTO restuarants (id, name, cuisinetype, website, phone, street, city, state, country, zipcode)
VALUES
    ('62c00cc7f6f6456b94998a5c714a23a1', 'Monster Cookie', 'Cookie', 'https://www.monstercookies.com/', '+1 502.123.4567', '123 Cookie Avenue', 'Bossville', 'KY', 'United States', '12345-6789'),
    ('f12d33b559e4477d84682a5ac2ad8f65', 'Pizza Pals', 'Pizza', 'https://www.pizza.com/', '+1 502.456.9786', '123 Pizza Place', 'Cheese Town', 'KY', 'United States', '12345-6789'),
    ('60fdc0e6976141c79d2f8037baf2dcbf', 'Donut Worry, Be Happy', 'Pastry', 'https://www.awesomedonuts.com/', '+1 502.648.5773', '123 Donut Way', 'Tasty', 'KY', 'United States', '12345'),
    ('7a9a986a3a4a4e61b0a3df01570f3fd8', 'Taco Time', 'Mexican', 'https://www.timefortacos.com/', '+1 502.123.6736', '123 Queso Parkway', 'Tortilla', 'KY', 'United States', '12345')
ON CONFLICT (id) DO NOTHING;