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

namespace TencentCloud.Dts.V20180330.Models
{
    using System.Collections.Generic;

    public class MigrateStepDetailInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 步骤序列
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StepNo")]
        public long? StepNo{ get; set; }

        /// <summary>
        /// 步骤展现名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StepName")]
        public string StepName{ get; set; }

        /// <summary>
        /// 步骤英文标识
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StepId")]
        public string StepId{ get; set; }

        /// <summary>
        /// 步骤状态:0-默认值,1-成功,2-失败,3-执行中,4-未执行
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public long? Status{ get; set; }

        /// <summary>
        /// 当前步骤开始的时间，格式为"yyyy-mm-dd hh:mm:ss"，该字段不存在或者为空是无意义
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public string StartTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "StepNo", this.StepNo);
            this.SetParamSimple(map, prefix + "StepName", this.StepName);
            this.SetParamSimple(map, prefix + "StepId", this.StepId);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
        }
    }
}

