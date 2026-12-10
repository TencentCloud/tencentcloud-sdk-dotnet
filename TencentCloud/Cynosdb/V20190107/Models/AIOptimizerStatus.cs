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

namespace TencentCloud.Cynosdb.V20190107.Models
{
    using System.Collections.Generic;

    public class AIOptimizerStatus : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>状态。closing-关闭中，closed-关闭，opening-开启中，training-训练中，trained-训练完成，train_failed-训练失败。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>开启时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OpenTime")]
        public string OpenTime{ get; set; }

        /// <summary>
        /// <p>训练进度</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TrainingProgress")]
        public long? TrainingProgress{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "OpenTime", this.OpenTime);
            this.SetParamSimple(map, prefix + "TrainingProgress", this.TrainingProgress);
        }
    }
}

