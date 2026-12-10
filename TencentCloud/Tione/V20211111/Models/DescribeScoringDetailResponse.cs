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

    public class DescribeScoringDetailResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// TaskId
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskId")]
        public string TaskId{ get; set; }

        /// <summary>
        /// 用户请求时的过滤器
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Filters")]
        public EvalFilter[] Filters{ get; set; }

        /// <summary>
        ///  此刻各数据集的打分情况
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DatasetProgress")]
        public DatasetProgress[] DatasetProgress{ get; set; }

        /// <summary>
        /// 返回的是第几条
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Index")]
        public ulong? Index{ get; set; }

        /// <summary>
        /// prompt、response和打分
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScoreInfo")]
        public ScoreInfo ScoreInfo{ get; set; }

        /// <summary>
        /// Tip 提示
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tip")]
        public string Tip{ get; set; }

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
            this.SetParamSimple(map, prefix + "TaskId", this.TaskId);
            this.SetParamArrayObj(map, prefix + "Filters.", this.Filters);
            this.SetParamArrayObj(map, prefix + "DatasetProgress.", this.DatasetProgress);
            this.SetParamSimple(map, prefix + "Index", this.Index);
            this.SetParamObj(map, prefix + "ScoreInfo.", this.ScoreInfo);
            this.SetParamSimple(map, prefix + "Tip", this.Tip);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

