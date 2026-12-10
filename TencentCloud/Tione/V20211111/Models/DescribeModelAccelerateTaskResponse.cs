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

    public class DescribeModelAccelerateTaskResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>模型加速任务详情</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelAccelerateTask")]
        public ModelAccelerateTask ModelAccelerateTask{ get; set; }

        /// <summary>
        /// <p>模型加速时长，单位s</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelAccRuntimeInSecond")]
        public ulong? ModelAccRuntimeInSecond{ get; set; }

        /// <summary>
        /// <p>模型加速任务开始时间</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelAccStartTime")]
        public string ModelAccStartTime{ get; set; }

        /// <summary>
        /// <p>模型加速任务结束时间</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelAccEndTime")]
        public string ModelAccEndTime{ get; set; }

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
            this.SetParamObj(map, prefix + "ModelAccelerateTask.", this.ModelAccelerateTask);
            this.SetParamSimple(map, prefix + "ModelAccRuntimeInSecond", this.ModelAccRuntimeInSecond);
            this.SetParamSimple(map, prefix + "ModelAccStartTime", this.ModelAccStartTime);
            this.SetParamSimple(map, prefix + "ModelAccEndTime", this.ModelAccEndTime);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

