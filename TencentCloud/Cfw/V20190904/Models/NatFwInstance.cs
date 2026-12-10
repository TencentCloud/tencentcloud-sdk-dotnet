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

namespace TencentCloud.Cfw.V20190904.Models
{
    using System.Collections.Generic;

    public class NatFwInstance : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// nat实例id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NatinsId")]
        public string NatinsId{ get; set; }

        /// <summary>
        /// nat实例名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NatinsName")]
        public string NatinsName{ get; set; }

        /// <summary>
        /// 实例所在地域
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Region")]
        public string Region{ get; set; }

        /// <summary>
        /// 0:新增模式，1:接入模式
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FwMode")]
        public long? FwMode{ get; set; }

        /// <summary>
        /// 0:正常状态， 1: 正在创建
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public long? Status{ get; set; }

        /// <summary>
        /// nat公网ip
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NatIp")]
        public string NatIp{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "NatinsId", this.NatinsId);
            this.SetParamSimple(map, prefix + "NatinsName", this.NatinsName);
            this.SetParamSimple(map, prefix + "Region", this.Region);
            this.SetParamSimple(map, prefix + "FwMode", this.FwMode);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "NatIp", this.NatIp);
        }
    }
}

