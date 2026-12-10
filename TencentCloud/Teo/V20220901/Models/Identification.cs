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

namespace TencentCloud.Teo.V20220901.Models
{
    using System.Collections.Generic;

    public class Identification : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 站点名称。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneName")]
        public string ZoneName{ get; set; }

        /// <summary>
        /// 验证子域名。验证站点时，该值为空。验证子域名是为具体子域名。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Domain")]
        public string Domain{ get; set; }

        /// <summary>
        /// 验证状态，取值有：
        /// <li> pending：验证中；</li>
        /// <li> finished：验证完成。</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// 站点归属权校验：Dns校验信息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Ascription")]
        public AscriptionInfo Ascription{ get; set; }

        /// <summary>
        /// 域名当前的 NS 记录。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OriginalNameServers")]
        public string[] OriginalNameServers{ get; set; }

        /// <summary>
        /// 站点归属权校验：文件校验信息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileAscription")]
        public FileAscriptionInfo FileAscription{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ZoneName", this.ZoneName);
            this.SetParamSimple(map, prefix + "Domain", this.Domain);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamObj(map, prefix + "Ascription.", this.Ascription);
            this.SetParamArraySimple(map, prefix + "OriginalNameServers.", this.OriginalNameServers);
            this.SetParamObj(map, prefix + "FileAscription.", this.FileAscription);
        }
    }
}

