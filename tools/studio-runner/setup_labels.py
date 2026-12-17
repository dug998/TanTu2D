from hub import Hub, ROOT

def main():
    hub = Hub()
    found = {v['name'] for v in hub.api(ROOT + '/labels?per_page=100')}
    for name, color in zip(['ready','running','review','blocked','done'],
                           ['0366d6','dbab09','6f42c1','b60205','22863a']):
        label = 'studio:' + name
        if label not in found:
            print(hub.api(ROOT + '/labels', {'name':label, 'color':color})['name'])

if __name__ == '__main__':
    main()
