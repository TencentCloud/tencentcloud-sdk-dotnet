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

    public class EvaluationModelDetailedStatus : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 模型名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelName")]
        public string ModelName{ get; set; }

        /// <summary>
        /// 模型索引，从1开始
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelIndex")]
        public long? ModelIndex{ get; set; }

        /// <summary>
        /// 该模型的评测状态，和ObjevalEvent保持一致
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// 模型下数据集的评测状态
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DatasetStatuses")]
        public EvaluationDatasetDetailedStatus[] DatasetStatuses{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ModelName", this.ModelName);
            this.SetParamSimple(map, prefix + "ModelIndex", this.ModelIndex);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamArrayObj(map, prefix + "DatasetStatuses.", this.DatasetStatuses);
        }
    }
}

