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

namespace TencentCloud.Ioa.V20220601.Models
{
    using System.Collections.Generic;

    public class NetDevRadiusInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>IP地址</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Ip")]
        public string Ip{ get; set; }

        /// <summary>
        /// <p>员工认证端口</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EmployeeAuthPort")]
        public long? EmployeeAuthPort{ get; set; }

        /// <summary>
        /// <p>员工计费端口</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EmployeeAccountingPort")]
        public long? EmployeeAccountingPort{ get; set; }

        /// <summary>
        /// <p>访客认证端口</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GuestAuthPort")]
        public long? GuestAuthPort{ get; set; }

        /// <summary>
        /// <p>访客计费端口</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GuestAccountingPort")]
        public long? GuestAccountingPort{ get; set; }

        /// <summary>
        /// <p>有线计费端口</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WiredAccountingPort")]
        public long? WiredAccountingPort{ get; set; }

        /// <summary>
        /// <p>有线认证端口</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WiredAuthPort")]
        public long? WiredAuthPort{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Ip", this.Ip);
            this.SetParamSimple(map, prefix + "EmployeeAuthPort", this.EmployeeAuthPort);
            this.SetParamSimple(map, prefix + "EmployeeAccountingPort", this.EmployeeAccountingPort);
            this.SetParamSimple(map, prefix + "GuestAuthPort", this.GuestAuthPort);
            this.SetParamSimple(map, prefix + "GuestAccountingPort", this.GuestAccountingPort);
            this.SetParamSimple(map, prefix + "WiredAccountingPort", this.WiredAccountingPort);
            this.SetParamSimple(map, prefix + "WiredAuthPort", this.WiredAuthPort);
        }
    }
}

