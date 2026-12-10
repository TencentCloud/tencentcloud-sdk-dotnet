/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Tcb.V20180608.Models
{
    using System.Collections.Generic;

    public class HTTPServiceRouteParam : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>路径</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Path")]
        public string Path{ get; set; }

        /// <summary>
        /// <p>上游资源类型。创建时必填，修改时可选填</p><p>枚举值：</p><ul><li>SCF： 云函数</li><li>CBR： 云托管</li><li>STATIC_STORE： 静态托管</li><li>WEB_SCF： web云函数</li><li>STORAGE： 云存储</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpstreamResourceType")]
        public string UpstreamResourceType{ get; set; }

        /// <summary>
        /// <p>上游资源名。创建时必填，修改时可选填。HTTPServiceRouteServiceType类型为STATIC_STORE时，可不填，默认staticstore；HTTPServiceRouteServiceType类型为STORAGE时，可不填，默认storage。其他上游类型必须填写准确的服务名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpstreamResourceName")]
        public string UpstreamResourceName{ get; set; }

        /// <summary>
        /// <p>上游资源版本。仅支持云函数，可填具体的版本，$DEFAULT:请求转发到资源，流量比例由资源控制；$LATEST: 请求转发到最新版本；为空默认是$DEFAULT</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpstreamResourceVersion")]
        public string UpstreamResourceVersion{ get; set; }

        /// <summary>
        /// <p>路径重写</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PathRewrite")]
        public HTTPServicePathRewrite PathRewrite{ get; set; }

        /// <summary>
        /// <p>是否开启安全域名。默认开启</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableSafeDomain")]
        public bool? EnableSafeDomain{ get; set; }

        /// <summary>
        /// <p>是否开启身份认证。默认关闭</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableAuth")]
        public bool? EnableAuth{ get; set; }

        /// <summary>
        /// <p>是否开启路径透传。默认关闭</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnablePathTransmission")]
        public bool? EnablePathTransmission{ get; set; }

        /// <summary>
        /// <p>QPS限频策略</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QPSPolicy")]
        public HTTPServiceRouteQPSPolicy QPSPolicy{ get; set; }

        /// <summary>
        /// <p>是否开启路由</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Enable")]
        public bool? Enable{ get; set; }

        /// <summary>
        /// <p>扩展字段，内部包含headers处理等</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Extension")]
        public HTTPServiceExtension Extension{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Path", this.Path);
            this.SetParamSimple(map, prefix + "UpstreamResourceType", this.UpstreamResourceType);
            this.SetParamSimple(map, prefix + "UpstreamResourceName", this.UpstreamResourceName);
            this.SetParamSimple(map, prefix + "UpstreamResourceVersion", this.UpstreamResourceVersion);
            this.SetParamObj(map, prefix + "PathRewrite.", this.PathRewrite);
            this.SetParamSimple(map, prefix + "EnableSafeDomain", this.EnableSafeDomain);
            this.SetParamSimple(map, prefix + "EnableAuth", this.EnableAuth);
            this.SetParamSimple(map, prefix + "EnablePathTransmission", this.EnablePathTransmission);
            this.SetParamObj(map, prefix + "QPSPolicy.", this.QPSPolicy);
            this.SetParamSimple(map, prefix + "Enable", this.Enable);
            this.SetParamObj(map, prefix + "Extension.", this.Extension);
        }
    }
}

