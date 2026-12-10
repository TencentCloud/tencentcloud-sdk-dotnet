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

    public class SetNatFwEipRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>bind：绑定eip；unbind：解绑eip；newAdd：新增防火墙弹性公网ip</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OperationType")]
        public string OperationType{ get; set; }

        /// <summary>
        /// <p>防火墙实例id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CfwInstance")]
        public string CfwInstance{ get; set; }

        /// <summary>
        /// <p>当OperationType 为bind或unbind操作时，使用该字段。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EipList")]
        public string[] EipList{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "OperationType", this.OperationType);
            this.SetParamSimple(map, prefix + "CfwInstance", this.CfwInstance);
            this.SetParamArraySimple(map, prefix + "EipList.", this.EipList);
        }
    }
}

