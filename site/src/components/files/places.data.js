import { fileArt, folderArt } from '../../lib/icons.js';
import { smallPicture } from '../wallpapers/wallpapers.view.js';

// The folders of the demo. "opens" is the id of the place that a folder leads to.
export const createPlaces = page => {
  const { t, decimal } = page;
  const folder = (name, opens) => ({ name, detail: t('Folder'), picture: folderArt(), opens });
  const file = (name, detail, label) => ({ name, detail, picture: fileArt(label) });
  const picture = (name, detail, wallpaper) => ({ name, detail, picture: smallPicture(page, wallpaper) });
  const you = t('You');
  const inYou = name => `${you} › ${name}`;

  return [
    {
      id: 'home', name: t('Home'), icon: 'home', trail: `Windows (C:) › ${t('Users')} › ${you}`,
      items: [
        folder(t('Desktop'), 'desktop'), folder(t('Documents'), 'docs'), folder(t('Downloads'), 'downloads'), folder(t('Pictures'), 'pictures'),
        folder(t('Music', 'folder')), folder(t('Videos')), folder(t('Projects'))
      ]
    },
    {
      id: 'desktop', name: t('Desktop'), icon: 'screen', trail: inYou(t('Desktop')),
      items: [folder(t('Projects')), picture(t('Trip.jpg'), `${decimal(2.1)} MB`, 'dunes'), file(t('List.txt'), '1 KB', 'TXT')]
    },
    {
      id: 'docs', name: t('Documents'), icon: 'page', trail: inYou(t('Documents')),
      items: [
        folder(t('College')), folder(t('Invoices')),
        file(t('Resume.pdf'), '184 KB', 'PDF'), file(t('Budget.xlsx'), '32 KB', 'XLS'), file(t('Report.docx'), '96 KB', 'DOC'), file(t('Ideas.md'), '4 KB', 'MD')
      ]
    },
    {
      id: 'downloads', name: t('Downloads'), icon: 'download', trail: inYou(t('Downloads')),
      items: [
        file('aura-dock.zip', '14 MB', 'ZIP'), file('Manual.pdf', `${decimal(3.2)} MB`, 'PDF'),
        picture(t('Wallpaper.jpg'), `${decimal(1.8)} MB`, 'jade'), file(t('Song.mp3'), `${decimal(6.4)} MB`, 'MP3')
      ]
    },
    {
      id: 'pictures', name: t('Pictures'), icon: 'picture', trail: inYou(t('Pictures')),
      items: [
        folder(t('Screenshots')),
        picture('Dunes.jpg', `${decimal(2.1)} MB`, 'dunes'), picture('Jade.jpg', `${decimal(1.8)} MB`, 'jade'), picture('Silk.jpg', `${decimal(2.4)} MB`, 'silk'),
        picture('Pixel.png', '940 KB', 'pixel'), picture('Breeze.jpg', `${decimal(1.2)} MB`, 'breeze')
      ]
    },
    {
      id: 'disk', name: 'Windows (C:)', icon: 'disk', trail: `${t('This PC')} › Windows (C:)`,
      items: [folder(t('Program Files')), folder('projects'), folder(t('Users'), 'home'), folder('Windows')]
    },
    {
      id: 'ubuntu', name: 'Ubuntu', icon: 'console', trail: 'Linux › Ubuntu',
      items: ['bin', 'etc', 'home', 'mnt', 'usr', 'var'].map(name => folder(name))
    },
    {
      id: 'nas', name: t('Shared folder'), icon: 'globe', trail: `${t('Network')} › ${t('Shared folder')}`,
      items: [folder(t('Backup')), folder(t('Family photos')), folder(t('Movies'))]
    }
  ];
};

export const createPlaceGroups = t => [
  { name: t('Favorites'), places: ['home', 'desktop', 'docs', 'downloads', 'pictures'] },
  { name: t('Devices'), places: ['disk'] },
  { name: 'Linux', places: ['ubuntu'] },
  { name: t('Network'), places: ['nas'] }
];
