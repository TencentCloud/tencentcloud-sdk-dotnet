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

namespace TencentCloud.Rce.V20260130.Models
{
    using System.Collections.Generic;

    public class Device : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>设备ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeviceId")]
        public string DeviceId{ get; set; }

        /// <summary>
        /// <p>App版本信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppVersion")]
        public string AppVersion{ get; set; }

        /// <summary>
        /// <p>品牌</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Brand")]
        public string Brand{ get; set; }

        /// <summary>
        /// <p>客户端IP</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClientIp")]
        public string ClientIp{ get; set; }

        /// <summary>
        /// <p>机型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Model")]
        public string Model{ get; set; }

        /// <summary>
        /// <p>网络类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetworkType")]
        public string NetworkType{ get; set; }

        /// <summary>
        /// <p>应用包名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PackageName")]
        public string PackageName{ get; set; }

        /// <summary>
        /// <p>平台</p><p>枚举值：</p><ul><li>2： Android</li><li>3： IOS</li><li>4： H5</li><li>5： 微信小程序</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Platform")]
        public string Platform{ get; set; }

        /// <summary>
        /// <p>系统版本</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SystemVersion")]
        public string SystemVersion{ get; set; }

        /// <summary>
        /// <p>SDK版本</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SdkBuildVersion")]
        public string SdkBuildVersion{ get; set; }

        /// <summary>
        /// <p>验签token，验签功能启用请联系我们。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SignToken")]
        public string SignToken{ get; set; }

        /// <summary>
        /// <p>token生成时间戳，毫秒级。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TokenTime")]
        public string TokenTime{ get; set; }

        /// <summary>
        /// <p>隐私浏览器类型，当检测到隐私浏览器时返回，仅H5。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrivacyBrowser")]
        public string PrivacyBrowser{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DeviceId", this.DeviceId);
            this.SetParamSimple(map, prefix + "AppVersion", this.AppVersion);
            this.SetParamSimple(map, prefix + "Brand", this.Brand);
            this.SetParamSimple(map, prefix + "ClientIp", this.ClientIp);
            this.SetParamSimple(map, prefix + "Model", this.Model);
            this.SetParamSimple(map, prefix + "NetworkType", this.NetworkType);
            this.SetParamSimple(map, prefix + "PackageName", this.PackageName);
            this.SetParamSimple(map, prefix + "Platform", this.Platform);
            this.SetParamSimple(map, prefix + "SystemVersion", this.SystemVersion);
            this.SetParamSimple(map, prefix + "SdkBuildVersion", this.SdkBuildVersion);
            this.SetParamSimple(map, prefix + "SignToken", this.SignToken);
            this.SetParamSimple(map, prefix + "TokenTime", this.TokenTime);
            this.SetParamSimple(map, prefix + "PrivacyBrowser", this.PrivacyBrowser);
        }
    }
}

