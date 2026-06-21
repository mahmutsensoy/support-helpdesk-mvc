#!/bin/bash
set -e

APP_DIR="/var/www/supporthelpdeskmvc.marcatsoftware.com"
SERVICE="support-helpdesk"

sudo mkdir -p "$APP_DIR"
sudo chown -R www-data:www-data "$APP_DIR"
sudo chmod -R 755 "$APP_DIR"
sudo chmod -R 775 "$APP_DIR/Data"

sudo cp support-helpdesk.service /etc/systemd/system/$SERVICE.service
sudo systemctl daemon-reload
sudo systemctl enable $SERVICE
sudo systemctl restart $SERVICE
