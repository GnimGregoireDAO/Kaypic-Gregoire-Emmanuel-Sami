/**
 * ?? Effet de Neige Hivernal - Version Canvas (Performance optimale)
 * Crée un effet de neige discret et élégant pour l'hiver
 */

(function() {
    'use strict';

    // Configuration
    const config = {
        snowflakeCount: 50,        // Nombre de flocons (discret)
        maxSize: 4,                // Taille max des flocons
        minSize: 2,                // Taille min des flocons
        maxSpeed: 1.5,             // Vitesse max de chute
        minSpeed: 0.5,             // Vitesse min de chute
        windStrength: 0.3,         // Force du vent (drift horizontal)
        opacity: 0.6               // Opacité globale
    };

    // Classe Snowflake
    class Snowflake {
        constructor(canvas) {
            this.canvas = canvas;
            this.reset();
        }

        reset() {
            this.x = Math.random() * this.canvas.width;
            this.y = Math.random() * -this.canvas.height;
            this.size = Math.random() * (config.maxSize - config.minSize) + config.minSize;
            this.speed = Math.random() * (config.maxSpeed - config.minSpeed) + config.minSpeed;
            this.drift = (Math.random() - 0.5) * config.windStrength;
            this.opacity = Math.random() * 0.5 + 0.3;
        }

        update() {
            this.y += this.speed;
            this.x += this.drift;

            // Reset si sort de l'écran
            if (this.y > this.canvas.height) {
                this.y = -10;
                this.x = Math.random() * this.canvas.width;
            }

            if (this.x > this.canvas.width) {
                this.x = 0;
            } else if (this.x < 0) {
                this.x = this.canvas.width;
            }
        }

        draw(ctx) {
            ctx.beginPath();
            ctx.arc(this.x, this.y, this.size, 0, Math.PI * 2);
            ctx.fillStyle = `rgba(255, 255, 255, ${this.opacity})`;
            ctx.fill();
        }
    }

    // Initialisation
    function initSnowfall() {
        // Créer le canvas
        const canvas = document.createElement('canvas');
        canvas.id = 'snowfall-canvas';
        canvas.style.position = 'fixed';
        canvas.style.top = '0';
        canvas.style.left = '0';
        canvas.style.width = '100%';
        canvas.style.height = '100%';
        canvas.style.pointerEvents = 'none';
        canvas.style.zIndex = '9999';
        canvas.style.opacity = config.opacity;
        document.body.appendChild(canvas);

        const ctx = canvas.getContext('2d');

        // Redimensionner le canvas
        function resizeCanvas() {
            canvas.width = window.innerWidth;
            canvas.height = window.innerHeight;
        }
        resizeCanvas();
        window.addEventListener('resize', resizeCanvas);

        // Créer les flocons
        const snowflakes = [];
        for (let i = 0; i < config.snowflakeCount; i++) {
            snowflakes.push(new Snowflake(canvas));
        }

        // Animation
        function animate() {
            ctx.clearRect(0, 0, canvas.width, canvas.height);

            snowflakes.forEach(snowflake => {
                snowflake.update();
                snowflake.draw(ctx);
            });

            requestAnimationFrame(animate);
        }

        animate();
    }

    // Démarrer l'effet quand le DOM est prêt
    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', initSnowfall);
    } else {
        initSnowfall();
    }

})();
