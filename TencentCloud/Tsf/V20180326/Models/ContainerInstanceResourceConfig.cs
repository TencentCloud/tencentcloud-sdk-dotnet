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

namespace TencentCloud.Tsf.V20180326.Models
{
    using System.Collections.Generic;

    public class ContainerInstanceResourceConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 实例导入方式，可多个，公有云为 ["R"]，独立版的取值有 "M" 脚本模式、"S" SSH 模式
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImportMode")]
        public string[] ImportMode{ get; set; }

        /// <summary>
        /// SSH 模式时，前端应该限制用户填这个数量的 master 主机信息
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MasterNumLimit")]
        public long? MasterNumLimit{ get; set; }

        /// <summary>
        /// SSH 模式时，前端应该限制用户填的最高数量的 node 主机信息
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeNumLimitPerSetup")]
        public long? NodeNumLimitPerSetup{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "ImportMode.", this.ImportMode);
            this.SetParamSimple(map, prefix + "MasterNumLimit", this.MasterNumLimit);
            this.SetParamSimple(map, prefix + "NodeNumLimitPerSetup", this.NodeNumLimitPerSetup);
        }
    }
}

