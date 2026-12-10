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

    public class DescribeEvaluationModelInfoListResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// BY_SUPPLIER 模式按供应商计数，BY_MODEL 模式按模型记录计数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalCount")]
        public long? TotalCount{ get; set; }

        /// <summary>
        /// 供应商视图；仅在 BY_SUPPLIER 模式返回；AuthorizationHTTPHeader.Value 永不返回
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SupplierList")]
        public Supplier[] SupplierList{ get; set; }

        /// <summary>
        /// 模型视图；仅在 BY_MODEL 模式返回
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelList")]
        public EvaluationModelView[] ModelList{ get; set; }

        /// <summary>
        /// 当前项目历史录入过的卡型候选，不是固定枚举
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GPUTypeHistoryList")]
        public string[] GPUTypeHistoryList{ get; set; }

        /// <summary>
        /// 唯一请求 ID，由服务端生成，每次请求都会返回（若请求因其他原因未能抵达服务端，则该次请求不会获得 RequestId）。定位问题时需要提供该次请求的 RequestId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TotalCount", this.TotalCount);
            this.SetParamArrayObj(map, prefix + "SupplierList.", this.SupplierList);
            this.SetParamArrayObj(map, prefix + "ModelList.", this.ModelList);
            this.SetParamArraySimple(map, prefix + "GPUTypeHistoryList.", this.GPUTypeHistoryList);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

