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

namespace TencentCloud.Tione.V20211111.Models
{
    using System.Collections.Generic;

    public class VpcSSHInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// vpc id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcId")]
        public string VpcId{ get; set; }

        /// <summary>
        /// 子网Id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubnetId")]
        public string SubnetId{ get; set; }

        /// <summary>
        /// 用户自定义映射域名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MappingDomain")]
        public string MappingDomain{ get; set; }

        /// <summary>
        /// 终端节点VIP
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrivateLinkVip")]
        public string PrivateLinkVip{ get; set; }

        /// <summary>
        /// SSH端口
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Port")]
        public long? Port{ get; set; }

        /// <summary>
        /// ssh访问命令
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LoginCommand")]
        public string LoginCommand{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "VpcId", this.VpcId);
            this.SetParamSimple(map, prefix + "SubnetId", this.SubnetId);
            this.SetParamSimple(map, prefix + "MappingDomain", this.MappingDomain);
            this.SetParamSimple(map, prefix + "PrivateLinkVip", this.PrivateLinkVip);
            this.SetParamSimple(map, prefix + "Port", this.Port);
            this.SetParamSimple(map, prefix + "LoginCommand", this.LoginCommand);
        }
    }
}

