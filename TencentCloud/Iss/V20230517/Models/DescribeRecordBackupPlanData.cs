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

namespace TencentCloud.Iss.V20230517.Models
{
    using System.Collections.Generic;

    public class DescribeRecordBackupPlanData : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 录像上云计划ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PlanId")]
        public string PlanId{ get; set; }

        /// <summary>
        /// 录像上云计划名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PlanName")]
        public string PlanName{ get; set; }

        /// <summary>
        /// 录像上云模板ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TemplateId")]
        public string TemplateId{ get; set; }

        /// <summary>
        /// 录像上云计划描述
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Describe")]
        public string Describe{ get; set; }

        /// <summary>
        /// 云文件生命周期
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LifeCycle")]
        public LifeCycleData LifeCycle{ get; set; }

        /// <summary>
        /// 录像上云计划状态，1:正常使用中，0:删除中，无法使用
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public long? Status{ get; set; }

        /// <summary>
        /// 通道数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChannelCount")]
        public long? ChannelCount{ get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateAt")]
        public string CreateAt{ get; set; }

        /// <summary>
        /// 修改时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateAt")]
        public string UpdateAt{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "PlanId", this.PlanId);
            this.SetParamSimple(map, prefix + "PlanName", this.PlanName);
            this.SetParamSimple(map, prefix + "TemplateId", this.TemplateId);
            this.SetParamSimple(map, prefix + "Describe", this.Describe);
            this.SetParamObj(map, prefix + "LifeCycle.", this.LifeCycle);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "ChannelCount", this.ChannelCount);
            this.SetParamSimple(map, prefix + "CreateAt", this.CreateAt);
            this.SetParamSimple(map, prefix + "UpdateAt", this.UpdateAt);
        }
    }
}

