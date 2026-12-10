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

namespace TencentCloud.Hasim.V20210716.Models
{
    using System.Collections.Generic;

    public class ModifyRuleRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 自动化规则名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 规则类型：用量类(101 当月|102有效期内)、位置类(201行政区|202移动距离)、网络质量类(301网络盲点)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public long? Type{ get; set; }

        /// <summary>
        /// 是否激活
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsActive")]
        public bool? IsActive{ get; set; }

        /// <summary>
        /// 触发动作：1 邮件 2 API请求 3 微信 4 停卡 5 地图标识为盲点
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Notice")]
        public long? Notice{ get; set; }

        /// <summary>
        /// 自动化规则ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleID")]
        public long? RuleID{ get; set; }

        /// <summary>
        /// 邮箱
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Email")]
        public string Email{ get; set; }

        /// <summary>
        /// 推送的API地址
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Url")]
        public string Url{ get; set; }

        /// <summary>
        /// 用量阈值
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataThreshold")]
        public long? DataThreshold{ get; set; }

        /// <summary>
        /// 行政区类型：1. 省份 2. 城市 3. 区
        /// </summary>
        [Newtonsoft.Json.JsonProperty("District")]
        public long? District{ get; set; }

        /// <summary>
        /// 心跳移动距离阈值
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Distance")]
        public long? Distance{ get; set; }

        /// <summary>
        /// 信号强度阈值
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SignalStrength")]
        public long? SignalStrength{ get; set; }

        /// <summary>
        /// 标签ID集合
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagIDs")]
        public long?[] TagIDs{ get; set; }

        /// <summary>
        /// 资费计划
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SalePlan")]
        public string SalePlan{ get; set; }

        /// <summary>
        /// 具体的账号
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UinAccount")]
        public string UinAccount{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "IsActive", this.IsActive);
            this.SetParamSimple(map, prefix + "Notice", this.Notice);
            this.SetParamSimple(map, prefix + "RuleID", this.RuleID);
            this.SetParamSimple(map, prefix + "Email", this.Email);
            this.SetParamSimple(map, prefix + "Url", this.Url);
            this.SetParamSimple(map, prefix + "DataThreshold", this.DataThreshold);
            this.SetParamSimple(map, prefix + "District", this.District);
            this.SetParamSimple(map, prefix + "Distance", this.Distance);
            this.SetParamSimple(map, prefix + "SignalStrength", this.SignalStrength);
            this.SetParamArraySimple(map, prefix + "TagIDs.", this.TagIDs);
            this.SetParamSimple(map, prefix + "SalePlan", this.SalePlan);
            this.SetParamSimple(map, prefix + "UinAccount", this.UinAccount);
        }
    }
}

