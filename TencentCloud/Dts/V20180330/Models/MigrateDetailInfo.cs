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

    public class MigrateDetailInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 总步骤数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StepAll")]
        public long? StepAll{ get; set; }

        /// <summary>
        /// 当前步骤
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StepNow")]
        public long? StepNow{ get; set; }

        /// <summary>
        /// 总进度,如："10"
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Progress")]
        public string Progress{ get; set; }

        /// <summary>
        /// 当前步骤进度,如:"1"
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CurrentStepProgress")]
        public string CurrentStepProgress{ get; set; }

        /// <summary>
        /// 主从差距，MB；在增量同步阶段有效，目前支持产品为：redis和mysql
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MasterSlaveDistance")]
        public long? MasterSlaveDistance{ get; set; }

        /// <summary>
        /// 主从差距，秒；在增量同步阶段有效，目前支持产品为：mysql
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecondsBehindMaster")]
        public long? SecondsBehindMaster{ get; set; }

        /// <summary>
        /// 步骤信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StepInfo")]
        public MigrateStepDetailInfo[] StepInfo{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "StepAll", this.StepAll);
            this.SetParamSimple(map, prefix + "StepNow", this.StepNow);
            this.SetParamSimple(map, prefix + "Progress", this.Progress);
            this.SetParamSimple(map, prefix + "CurrentStepProgress", this.CurrentStepProgress);
            this.SetParamSimple(map, prefix + "MasterSlaveDistance", this.MasterSlaveDistance);
            this.SetParamSimple(map, prefix + "SecondsBehindMaster", this.SecondsBehindMaster);
            this.SetParamArrayObj(map, prefix + "StepInfo.", this.StepInfo);
        }
    }
}

