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

    public class ActionFieldConfigResult : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 动作ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ActionId")]
        public ulong? ActionId{ get; set; }

        /// <summary>
        /// 动作名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ActionName")]
        public string ActionName{ get; set; }

        /// <summary>
        /// 动作对应的栏位配置详情
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConfigDetail")]
        public ActionFieldConfigDetail[] ConfigDetail{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ActionId", this.ActionId);
            this.SetParamSimple(map, prefix + "ActionName", this.ActionName);
            this.SetParamArrayObj(map, prefix + "ConfigDetail.", this.ConfigDetail);
        }
    }
}

