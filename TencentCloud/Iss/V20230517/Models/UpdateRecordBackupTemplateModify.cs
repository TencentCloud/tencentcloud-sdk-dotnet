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

    public class UpdateRecordBackupTemplateModify : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 模板名称（不修改名称时，不需要带该字段）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TemplateName")]
        public string TemplateName{ get; set; }

        /// <summary>
        /// 上云时间段（按周进行设置，支持一天设置多个时间段，每个时间段不小于10分钟）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimeSections")]
        public RecordTemplateTimeSections[] TimeSections{ get; set; }

        /// <summary>
        /// 录像时间段（按周进行设置，支持一天设置多个时间段，每个时间段不小于10分钟）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DevTimeSections")]
        public RecordTemplateTimeSections[] DevTimeSections{ get; set; }

        /// <summary>
        /// 上云倍速（支持1，2，4倍速）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Scale")]
        public long? Scale{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TemplateName", this.TemplateName);
            this.SetParamArrayObj(map, prefix + "TimeSections.", this.TimeSections);
            this.SetParamArrayObj(map, prefix + "DevTimeSections.", this.DevTimeSections);
            this.SetParamSimple(map, prefix + "Scale", this.Scale);
        }
    }
}

