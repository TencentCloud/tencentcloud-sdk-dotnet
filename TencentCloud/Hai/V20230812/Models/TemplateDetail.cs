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

namespace TencentCloud.Hai.V20230812.Models
{
    using System.Collections.Generic;

    public class TemplateDetail : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 模板id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TemplateId")]
        public string TemplateId{ get; set; }

        /// <summary>
        /// 部署方式
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeployMode")]
        public string DeployMode{ get; set; }

        /// <summary>
        /// 推理引擎
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EngineType")]
        public string EngineType{ get; set; }

        /// <summary>
        /// 算力详情
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ComputeSet")]
        public ComputeDetail[] ComputeSet{ get; set; }

        /// <summary>
        /// 当前部署模板所支持的增强功能
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SupportFunc")]
        public string[] SupportFunc{ get; set; }

        /// <summary>
        /// 
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RoleComputeSet")]
        public ComputeDetail[] RoleComputeSet{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TemplateId", this.TemplateId);
            this.SetParamSimple(map, prefix + "DeployMode", this.DeployMode);
            this.SetParamSimple(map, prefix + "EngineType", this.EngineType);
            this.SetParamArrayObj(map, prefix + "ComputeSet.", this.ComputeSet);
            this.SetParamArraySimple(map, prefix + "SupportFunc.", this.SupportFunc);
            this.SetParamArrayObj(map, prefix + "RoleComputeSet.", this.RoleComputeSet);
        }
    }
}

