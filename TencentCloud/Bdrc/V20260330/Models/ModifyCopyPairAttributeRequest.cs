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

namespace TencentCloud.Bdrc.V20260330.Models
{
    using System.Collections.Generic;

    public class ModifyCopyPairAttributeRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>要修改属性的复制对ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CopyPairId")]
        public string CopyPairId{ get; set; }

        /// <summary>
        /// <p>要修改的复制对类型，可选值：INSTANCE。</p><p>枚举值：</p><ul><li>INSTANCE： CVM复制对</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CopyPairType")]
        public string CopyPairType{ get; set; }

        /// <summary>
        /// <p>修改复制对名称（长度最大支持 64 个字符）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CopyPairName")]
        public string CopyPairName{ get; set; }

        /// <summary>
        /// <p>容灾端实例类型（仅容灾端CVM未创建时可修改）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceType")]
        public string InstanceType{ get; set; }

        /// <summary>
        /// <p>容灾端实例VPC IP（仅容灾端CVM未创建时可修改）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrivateIpAddress")]
        public string PrivateIpAddress{ get; set; }

        /// <summary>
        /// <p>是否使用默认IP，与PrivateIpAddress互斥，不能同时使用（仅容灾端CVM未创建时可修改）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UseDefaultPrivateIp")]
        public bool? UseDefaultPrivateIp{ get; set; }

        /// <summary>
        /// <p>实例登录设置，需要修改的时候才传（仅容灾端CVM未创建时可修改）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LoginSettings")]
        public LoginSettings LoginSettings{ get; set; }

        /// <summary>
        /// <p>是否自动生成密码，与LoginSettings互斥，不能同时使用（仅容灾端CVM未创建时可修改）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UseDefaultPassword")]
        public bool? UseDefaultPassword{ get; set; }

        /// <summary>
        /// <p>容灾端 CVM Host Name，传空字符串代表改为默认生成（仅容灾端CVM未创建时可修改）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HostName")]
        public string HostName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "CopyPairId", this.CopyPairId);
            this.SetParamSimple(map, prefix + "CopyPairType", this.CopyPairType);
            this.SetParamSimple(map, prefix + "CopyPairName", this.CopyPairName);
            this.SetParamSimple(map, prefix + "InstanceType", this.InstanceType);
            this.SetParamSimple(map, prefix + "PrivateIpAddress", this.PrivateIpAddress);
            this.SetParamSimple(map, prefix + "UseDefaultPrivateIp", this.UseDefaultPrivateIp);
            this.SetParamObj(map, prefix + "LoginSettings.", this.LoginSettings);
            this.SetParamSimple(map, prefix + "UseDefaultPassword", this.UseDefaultPassword);
            this.SetParamSimple(map, prefix + "HostName", this.HostName);
        }
    }
}

