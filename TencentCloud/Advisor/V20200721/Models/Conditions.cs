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

namespace TencentCloud.Advisor.V20200721.Models
{
    using System.Collections.Generic;

    public class Conditions : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 警告条件ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConditionId")]
        public ulong? ConditionId{ get; set; }

        /// <summary>
        /// 警告级别，2:中风险，3:高风险
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Level")]
        public ulong? Level{ get; set; }

        /// <summary>
        /// 警告级别描述
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LevelDesc")]
        public string LevelDesc{ get; set; }

        /// <summary>
        /// 警告条件描述
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Desc")]
        public string Desc{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ConditionId", this.ConditionId);
            this.SetParamSimple(map, prefix + "Level", this.Level);
            this.SetParamSimple(map, prefix + "LevelDesc", this.LevelDesc);
            this.SetParamSimple(map, prefix + "Desc", this.Desc);
        }
    }
}

