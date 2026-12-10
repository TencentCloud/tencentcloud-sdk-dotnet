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

namespace TencentCloud.Monitor.V20180724.Models
{
    using System.Collections.Generic;

    public class TaskStepInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 步骤名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Step")]
        public string Step{ get; set; }

        /// <summary>
        /// 生命周期
        /// pending : 步骤未开始
        /// running: 步骤执行中
        /// success: 步骤成功完成
        /// failed: 步骤失败
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LifeState")]
        public string LifeState{ get; set; }

        /// <summary>
        /// 步骤开始时间
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartAt")]
        public string StartAt{ get; set; }

        /// <summary>
        /// 步骤结束时间
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndAt")]
        public string EndAt{ get; set; }

        /// <summary>
        /// 若步骤生命周期为failed,则此字段显示错误信息
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FailedMsg")]
        public string FailedMsg{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Step", this.Step);
            this.SetParamSimple(map, prefix + "LifeState", this.LifeState);
            this.SetParamSimple(map, prefix + "StartAt", this.StartAt);
            this.SetParamSimple(map, prefix + "EndAt", this.EndAt);
            this.SetParamSimple(map, prefix + "FailedMsg", this.FailedMsg);
        }
    }
}

