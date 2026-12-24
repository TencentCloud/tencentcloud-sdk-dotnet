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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class VipConfigItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// CKafka 接入地址，格式为域名或 IP 加端口，例如 kafka.example.com:9092
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Vip")]
        public string Vip{ get; set; }

        /// <summary>
        /// 是否需要密码认证
        /// 枚举值：
        /// 0：不需要密码
        /// 1：需要密码
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HasPwd")]
        public long? HasPwd{ get; set; }

        /// <summary>
        /// 是否启用 SSL
        /// 枚举值：
        /// 0：未启用
        /// 1：已启用
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableSSL")]
        public long? EnableSSL{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Vip", this.Vip);
            this.SetParamSimple(map, prefix + "HasPwd", this.HasPwd);
            this.SetParamSimple(map, prefix + "EnableSSL", this.EnableSSL);
        }
    }
}

