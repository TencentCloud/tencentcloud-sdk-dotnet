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

namespace TencentCloud.Dts.V20180330.Models
{
    using System.Collections.Generic;

    public class DstInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 目标实例地域，如ap-guangzhou
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Region")]
        public string Region{ get; set; }

        /// <summary>
        /// 目标实例ID，如cdb-jd92ijd8
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// 目标实例vip。已废弃，无需填写
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Ip")]
        [System.Obsolete]
        public string Ip{ get; set; }

        /// <summary>
        /// 目标实例vport。已废弃，无需填写
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Port")]
        [System.Obsolete]
        public long? Port{ get; set; }

        /// <summary>
        /// 目前只对MySQL有效。当为整实例迁移时，1-只读，0-可读写。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReadOnly")]
        public long? ReadOnly{ get; set; }

        /// <summary>
        /// 目标数据库账号
        /// </summary>
        [Newtonsoft.Json.JsonProperty("User")]
        public string User{ get; set; }

        /// <summary>
        /// 目标数据库密码
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Password")]
        public string Password{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Region", this.Region);
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "Ip", this.Ip);
            this.SetParamSimple(map, prefix + "Port", this.Port);
            this.SetParamSimple(map, prefix + "ReadOnly", this.ReadOnly);
            this.SetParamSimple(map, prefix + "User", this.User);
            this.SetParamSimple(map, prefix + "Password", this.Password);
        }
    }
}

