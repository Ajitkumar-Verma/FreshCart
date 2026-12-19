// Swagger UI's filter box only matches tags (controller names). This plugin also matches each
// endpoint's path, HTTP method and summary, so "cancel", "orders/{orderId}" or "post checkout" work.
// Every word typed must appear. Loaded from <head> before the Swagger bundle, so it wraps the
// bundle's constructor as the bundle script assigns it to window.
;(function () {
  var bundle

  function endpointFilter() {
    return {
      fn: {
        opsFilter: function (taggedOps, phrase) {
          var words = String(phrase || '')
            .toLowerCase()
            .split(/\s+/)
            .filter(Boolean)

          return taggedOps
            .map(function (tag, tagName) {
              var operations = tag.get('operations').filter(function (op) {
                var text = [
                  tagName,
                  op.get('method'),
                  op.get('path'),
                  op.getIn(['operation', 'summary']) || '',
                  op.getIn(['operation', 'description']) || '',
                ]
                  .join(' ')
                  .toLowerCase()

                return words.every(function (word) {
                  return text.indexOf(word) !== -1
                })
              })

              return tag.set('operations', operations)
            })
            .filter(function (tag) {
              return tag.get('operations').size > 0
            })
        },
      },
    }
  }

  Object.defineProperty(window, 'SwaggerUIBundle', {
    configurable: true,
    get: function () {
      return bundle
    },
    set: function (original) {
      var wrapped = function (config) {
        config.plugins = (config.plugins || []).concat([endpointFilter])

        return original(config)
      }

      Object.assign(wrapped, original)
      bundle = wrapped
    },
  })
})()
