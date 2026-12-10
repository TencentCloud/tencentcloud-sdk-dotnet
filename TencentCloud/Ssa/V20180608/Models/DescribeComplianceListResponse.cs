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

namespace TencentCloud.Ssa.V20180608.Models
{
    using System.Collections.Generic;

    public class DescribeComplianceListResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 检查项列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Data")]
        public DataCompliance[] Data{ get; set; }

        /// <summary>
        /// 总检查资产数
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetTotalNum")]
        public long? AssetTotalNum{ get; set; }

        /// <summary>
        /// 总检查项
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConfigTotalNum")]
        public long? ConfigTotalNum{ get; set; }

        /// <summary>
        /// 唯一请求 ID，每次请求都会返回。定位问题时需要提供该次请求的 RequestId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArrayObj(map, prefix + "Data.", this.Data);
            this.SetParamSimple(map, prefix + "AssetTotalNum", this.AssetTotalNum);
            this.SetParamSimple(map, prefix + "ConfigTotalNum", this.ConfigTotalNum);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

