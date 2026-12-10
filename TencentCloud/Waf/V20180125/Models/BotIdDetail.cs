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

namespace TencentCloud.Waf.V20180125.Models
{
    using System.Collections.Generic;

    public class BotIdDetail : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 规则ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleId")]
        public string RuleId{ get; set; }

        /// <summary>
        /// 规则名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BotId")]
        public string BotId{ get; set; }

        /// <summary>
        /// 规则开关
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public bool? Status{ get; set; }

        /// <summary>
        /// 规则动作
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Action")]
        public string Action{ get; set; }

        /// <summary>
        /// 风险等级
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Level")]
        public long? Level{ get; set; }

        /// <summary>
        /// "cbe-01": "爬虫型BOT",
        /// 	"cbe-02": "刷量型BOT",
        /// 	"cbe-03": "账号穷举型BOT",
        /// 	"cbe-04": "恶意扫描型BOT",
        /// 	"cbe-05": "DDoS型BOT",
        /// 	"cbe-06": "垃圾邮件发送型BOT",
        /// 	"cbe-07": "社交媒体自动化型BOT",
        /// 	"cbe-08": "竞争对手数据收集型BOT",
        /// 	"cbe-09": "恶意软件传播型BOT"
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BotIdType")]
        public string BotIdType{ get; set; }

        /// <summary>
        /// 修改时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModifyTime")]
        public long? ModifyTime{ get; set; }

        /// <summary>
        /// 插入时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InsertTime")]
        public long? InsertTime{ get; set; }

        /// <summary>
        /// 规则描述
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// 影响
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Influence")]
        public string Influence{ get; set; }

        /// <summary>
        /// 重定向路径
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Redirect")]
        public string Redirect{ get; set; }

        /// <summary>
        /// 是否关联事件
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HasEvent")]
        public bool? HasEvent{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "RuleId", this.RuleId);
            this.SetParamSimple(map, prefix + "BotId", this.BotId);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "Action", this.Action);
            this.SetParamSimple(map, prefix + "Level", this.Level);
            this.SetParamSimple(map, prefix + "BotIdType", this.BotIdType);
            this.SetParamSimple(map, prefix + "ModifyTime", this.ModifyTime);
            this.SetParamSimple(map, prefix + "InsertTime", this.InsertTime);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "Influence", this.Influence);
            this.SetParamSimple(map, prefix + "Redirect", this.Redirect);
            this.SetParamSimple(map, prefix + "HasEvent", this.HasEvent);
        }
    }
}

