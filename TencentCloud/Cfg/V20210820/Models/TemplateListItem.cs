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

namespace TencentCloud.Cfg.V20210820.Models
{
    using System.Collections.Generic;

    public class TemplateListItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 经验库ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TemplateId")]
        public long? TemplateId{ get; set; }

        /// <summary>
        /// 经验库标题
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TemplateTitle")]
        public string TemplateTitle{ get; set; }

        /// <summary>
        /// 经验库描述
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TemplateDescription")]
        public string TemplateDescription{ get; set; }

        /// <summary>
        /// 经验库标签
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TemplateTag")]
        public string TemplateTag{ get; set; }

        /// <summary>
        /// 经验库状态。1 -- 使用中，2 -- 停用
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TemplateIsUsed")]
        public long? TemplateIsUsed{ get; set; }

        /// <summary>
        /// 经验库创建时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TemplateCreateTime")]
        public string TemplateCreateTime{ get; set; }

        /// <summary>
        /// 经验库更新时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TemplateUpdateTime")]
        public string TemplateUpdateTime{ get; set; }

        /// <summary>
        /// 经验库关联的任务数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TemplateUsedNum")]
        public long? TemplateUsedNum{ get; set; }

        /// <summary>
        /// 经验库来源 0-自建经验 1-专家推荐
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TemplateSource")]
        public long? TemplateSource{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TemplateId", this.TemplateId);
            this.SetParamSimple(map, prefix + "TemplateTitle", this.TemplateTitle);
            this.SetParamSimple(map, prefix + "TemplateDescription", this.TemplateDescription);
            this.SetParamSimple(map, prefix + "TemplateTag", this.TemplateTag);
            this.SetParamSimple(map, prefix + "TemplateIsUsed", this.TemplateIsUsed);
            this.SetParamSimple(map, prefix + "TemplateCreateTime", this.TemplateCreateTime);
            this.SetParamSimple(map, prefix + "TemplateUpdateTime", this.TemplateUpdateTime);
            this.SetParamSimple(map, prefix + "TemplateUsedNum", this.TemplateUsedNum);
            this.SetParamSimple(map, prefix + "TemplateSource", this.TemplateSource);
        }
    }
}

