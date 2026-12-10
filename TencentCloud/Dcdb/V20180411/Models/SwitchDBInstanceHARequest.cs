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

namespace TencentCloud.Dcdb.V20180411.Models
{
    using System.Collections.Generic;

    public class SwitchDBInstanceHARequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 实例Id，形如 tdsql-ow728lmc。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// 指定可用区标识符，具体含义由zoneMode参数决定。 
        /// 
        /// - 当zoneMode为target时表示目标可用区 
        /// 
        /// - 当zoneMode为avoid时表示需避开的故障可用区
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Zone")]
        public string Zone{ get; set; }

        /// <summary>
        /// 指定分片实例id进行切换
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ShardInstanceIds")]
        public string[] ShardInstanceIds{ get; set; }

        /// <summary>
        /// 可用区模式选择器，定义zone参数的语义类型。  - 默认值：target  - 可选值：target, avoid
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneMode")]
        public string ZoneMode{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "Zone", this.Zone);
            this.SetParamArraySimple(map, prefix + "ShardInstanceIds.", this.ShardInstanceIds);
            this.SetParamSimple(map, prefix + "ZoneMode", this.ZoneMode);
        }
    }
}

