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

namespace TencentCloud.Tke.V20220501.Models
{
    using System.Collections.Generic;

    public class HealthCheckTemplateRule : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 健康检测项目名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 健康检测规则描述
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// 修复动作
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RepairAction")]
        public string RepairAction{ get; set; }

        /// <summary>
        /// 修复影响
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RepairEffect")]
        public string RepairEffect{ get; set; }

        /// <summary>
        /// 是否建议开启检测
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ShouldEnable")]
        public bool? ShouldEnable{ get; set; }

        /// <summary>
        /// 是否建议修复
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ShouldRepair")]
        public bool? ShouldRepair{ get; set; }

        /// <summary>
        /// 问题严重程度
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Severity")]
        public string Severity{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "RepairAction", this.RepairAction);
            this.SetParamSimple(map, prefix + "RepairEffect", this.RepairEffect);
            this.SetParamSimple(map, prefix + "ShouldEnable", this.ShouldEnable);
            this.SetParamSimple(map, prefix + "ShouldRepair", this.ShouldRepair);
            this.SetParamSimple(map, prefix + "Severity", this.Severity);
        }
    }
}

