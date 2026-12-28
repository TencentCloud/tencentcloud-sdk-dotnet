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

namespace TencentCloud.Dts.V20211206.Models
{
    using System.Collections.Generic;

    public class CheckStep : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 步骤编号
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StepNo")]
        public ulong? StepNo{ get; set; }

        /// <summary>
        /// 步骤Id， 如：ConnectDBCheck、VersionCheck、SrcPrivilegeCheck等，具体校验项和源目标实例相关
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StepId")]
        public string StepId{ get; set; }

        /// <summary>
        /// 步骤名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StepName")]
        public string StepName{ get; set; }

        /// <summary>
        /// <p>检查步骤结果</p><p>枚举值：</p><ul><li>pass： 校验通过</li><li>failed： 校验失败</li><li>warning： 校验有告警，但仍通过</li><li>notStarted： 校验还未开始进行</li><li>blocked： 检验阻塞</li><li>error： 执行出错</li><li>skipped： 已跳过</li><li>running： 执行中</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StepStatus")]
        public string StepStatus{ get; set; }

        /// <summary>
        /// 此检查步骤的错误消息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StepMessage")]
        public string StepMessage{ get; set; }

        /// <summary>
        /// 每个检查步骤里的具体检查项
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DetailCheckItems")]
        public DetailCheckItem[] DetailCheckItems{ get; set; }

        /// <summary>
        /// 是否已跳过
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HasSkipped")]
        public bool? HasSkipped{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "StepNo", this.StepNo);
            this.SetParamSimple(map, prefix + "StepId", this.StepId);
            this.SetParamSimple(map, prefix + "StepName", this.StepName);
            this.SetParamSimple(map, prefix + "StepStatus", this.StepStatus);
            this.SetParamSimple(map, prefix + "StepMessage", this.StepMessage);
            this.SetParamArrayObj(map, prefix + "DetailCheckItems.", this.DetailCheckItems);
            this.SetParamSimple(map, prefix + "HasSkipped", this.HasSkipped);
        }
    }
}

