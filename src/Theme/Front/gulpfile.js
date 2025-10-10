/* ------------------------------------------------------------------------------
 *
 *  # Gulp file
 *
 *  Gulp tasks for Limitless template
 *
 *  Includes following tasks:
 *  # gulp lint - lints core JS files, excluding libraries
 *  # gulp sass - compiles SCSS files. Depends on variables defined below
 *  # gulp watch - watches for changes in all SCSS files and automatically recompiles them
 *  # gulp default - runs default set of tasks. Configurable by user
 *  # gulp icons - compiles icon set
 *  # gulp ckeditor - compiles ckeditor
 *  # gulp front - compila para o front
 *
 * ---------------------------------------------------------------------------- */
/* ------------------------------------------------------------------------------
 *
 *  # Arquivo Gulp
 *
 *  Task para execução: gulp front
 * ---------------------------------------------------------------------------- */

// Configuration
// ------------------------------

// Define variables
const   projNome = "Selo Digital";
const   layout = 'layout_1',        // 'layout_1', 'layout_2', 'layout_3', 'layout_4', 'layout_5', 'layout_6'
        theme = 'default',          // 'default', 'material' or 'dark'
        type = 'seed',              // 'full' or 'seed'
        iconsets = ['Phosphor','fontawesome','icomoon'];       // 'icomoon' (default), 'fontawesome', 'material',

let syspath = '../BackOffice/SD.BackOffice.Site/assets';
let iconPath = '';
let fontsPath = '';
let scriptsPath = '';
let lessPath = '';
let audioPath = '';

let _IgnorarCopias = false;

// Define plugins
const { src, dest, watch, series } = require('gulp'),
    postcss = require('gulp-postcss'),
    autoprefixer = require('autoprefixer'),
    jshint = require('gulp-jshint'),
    compileSass = require('gulp-sass')(require('sass'));
    minifyCss = require('gulp-clean-css'),
    concat = require('gulp-concat'),
    rename = require('gulp-rename'),
    prompt = require('gulp-prompt'),
    rtlcss = require('gulp-rtlcss'),
    readline = require('readline'),
    path = require('path'),
    exec = require('child_process').exec,
    log = require('fancy-log');
    

// Setup tasks
// ------------------------------

//Backoffice
async function SetarPath() {

    iconPath =  syspath + '/css/icones/';
    lessPath = syspath + '/css/less/';
    fontsPath =  syspath + '/fonts/';
    scriptsPath =  syspath + '/scripts/';
    audioPath =  syspath + '/audios/';
    syspath =   syspath + '/css/limitless';

    log('Setado caminho do tema: ');
    log('Icones: ' + iconPath);
    log('Styles: ' + syspath);
    log('Fontes: ' + fontsPath);
    log('Scripts: ' + scriptsPath);
}

//
// SCSS compilation
//

// Autoprefixer config
const processors = [
    autoprefixer({
        overrideBrowserslist: [
            '>= 1%',
            'last 1 major version',
            'Chrome >= 45',
            'Firefox >= 38',
            'Edge >= 12',
            'Explorer >= 10',
            'iOS >= 9',
            'Safari >= 9',
            'Android >= 4.4',
            'Opera >= 30'
        ],
        map: false
    })
];

// Torne-o dinâmico alterando as variáveis principais. Sensível à localização: certifique-se
// os caminhos estão corretos se você precisar usar um local de ativos personalizado
function GerarSaas() {

        return src('scss/layouts/' + layout + '/compile/*.scss')
            .pipe(compileSass().on('error', compileSass.logError))
            .pipe(postcss(processors))
            .pipe(dest(syspath))
            .pipe(minifyCss({
                level: {1: {specialComments: 0}}
            }))
            .pipe(rename({
                suffix: ".min"
            }))
            .pipe(dest(syspath))
            .pipe(concat('all.min.css'))
            .pipe(dest(syspath))
            .on('close',()=>{
                log("Arquivo css criado em:");
                log(syspath + '/all.min.css');
            });


}

// Icons
async function GerarIcones() {


        for(i=0;i<iconsets.length;i++){
                const iconset = iconsets[i];
                log("Criando Iconset:" + iconset);
                await src('scss/shared/icons/' + iconset + '/compile/*.scss')
                .pipe(compileSass().on('error', compileSass.logError))
                .pipe(postcss(processors))
                .pipe(minifyCss({
                    level: {1: {specialComments: 0}}
                }))
                .pipe(rename(
                    iconset + ".min.css"
                ))
                .pipe(dest(iconPath));
        }
    
}

function CopiarIconFontes(){

    return new Promise(resolve=>{

        exec('mkdir "' + path.resolve(fontsPath) + '\\"')

        for(i=0;i<iconsets.length;i++){

            //log("Copiando: " + iconsets[i]);
            const cmdLine = 'copy /y /b "' + path.resolve() + "\\scss\\iconfonts\\" + iconsets[i] + '\\fonts\\*.*" "' + path.resolve(fontsPath) + '\\"';
            log("Copiando: " + iconsets[i]);

            exec(cmdLine, function (err, stdout, stderr) {
                    if (stderr && stderr.length > 0){
                        console.log(stderr);
                    }
            });


        };

        resolve(); 
    });
    


}
async function ConfirmarAdicionais(){


       const rl = readline.createInterface({
          input: process.stdin,
          output: process.stdout
        });

        function ask(Questao) {
          return new Promise(resolve => {
            rl.question(Questao, input => resolve(input));
          });
        }

       return ask ('Deseja copiar ítens adicionais como Scripts, Less, Audio? [s/n] ')
       .then(async (ret)=>{ 
   
            rl.close();

            if (!(ret=='s' || ret == 'S')) _IgnorarCopias = true;

        });

}
 
 async function CopiarScripts(){

    if (_IgnorarCopias) return;

       const rl = readline.createInterface({
          input: process.stdin,
          output: process.stdout
        });

        function ask(Questao) {
          return new Promise(resolve => {
            rl.question(Questao, input => resolve(input));
          });
        }

       return ask ('Deseja copiar e SUBSTITUIR os scripts atuais pelos originais? [s/n] ')
       .then((ret)=>{ 
   
            if (ret=='s' || ret == 'S') {
                log("Copiando scripts essenciais");

                src("scss/shared/js/essenciais/**/*")
                .pipe(dest(scriptsPath + "/essenciais/"))
            }

            return ask('Deseja copiar e SUBSTITUIR os scripts de plugins padrões atuais pelos originais? [s/n] ');

        })
        .then((ret)=>{

            if (!(ret=='s' || ret == 'S')) return;

            rl.close();

            log("Copiando de plugins");

            src("scss/shared/js/plugins/**/*")
            .pipe(dest(scriptsPath + "/plugins"))

        });

}
async function CopiarLess(){

    if (_IgnorarCopias) return;

       const rl = readline.createInterface({
          input: process.stdin,
          output: process.stdout
        });

        function ask(Questao) {
          return new Promise(resolve => {
            rl.question(Questao, input => resolve(input));
          });
        }

       return ask ('Deseja copiar e SUBSTITUIR os arquivos LESS originais? [s/n] ')
       .then((ret)=>{ 
   
            rl.close();

            if (ret=='s' || ret == 'S') {
                log("Copiando arquivos less");

                src(["scss/shared/less/**/*.less", "scss/shared/less/**/*.Less", "!scss/shared/less/**/*.sublime-project"])
                .pipe(dest(lessPath))
            }

            return ret;

        })
        .then((ret)=>{

            if (!(ret=='s' || ret == 'S')) return;

            src("scss/shared/less/template.sublime-project")
            .pipe(rename(projNome + '.sublime-project'))
            .pipe(dest(lessPath))

        });

}
 async function CopiarAudios(){

    if (_IgnorarCopias) return;
    
       const rl = readline.createInterface({
          input: process.stdin,
          output: process.stdout
        });

        function ask(Questao) {
          return new Promise(resolve => {
            rl.question(Questao, input => resolve(input));
          });
        }

       return ask ('Deseja copiar e SUBSTITUIR os arquivos de Audio originais? [s/n] ')
       .then(async (ret)=>{ 
   
            rl.close();

            if (!(ret=='s' || ret == 'S')) return;

            log("Copiando arquivos MP3");

            await src("scss/shared/audios/**/*")
            .pipe(dest(audioPath))

            const cmdLine = 'copy /y /b "' + path.resolve() + '\\scss\\shared\\audios\\*.*" "' + path.resolve(audioPath) + '\\"';
            exec(cmdLine, function (err, stdout, stderr) {
                    if (stderr && stderr.length > 0){
                        console.log(stderr);
                    }
            });
        });

}

// CKEditor
function ckeditor() {

    return src('scss/layouts/' + layout + '/' + theme + '/compile/ckeditor/*.scss')
        .pipe(compileSass().on('error', compileSass.logError))
        .pipe(postcss(processors))
        .pipe(minifyCss({
            level: { 1: { specialComments: 0 } }
        }))
        .pipe(dest('js/plugins/editors/ckeditor/skins/' + theme + '/'));

}

//
// Default task
//

exports.default =  series(SetarPath, GerarSaas, GerarIcones, CopiarIconFontes,ConfirmarAdicionais, CopiarScripts, CopiarLess, CopiarAudios);

// exports.ckeditor = ckeditor;