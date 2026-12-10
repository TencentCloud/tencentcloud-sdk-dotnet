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

namespace TencentCloud.Iotvideoindustry.V20201201.Models
{
    using System.Collections.Generic;

    public class SceneItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 场景ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IntId")]
        public long? IntId{ get; set; }

        /// <summary>
        /// 用户UIN
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uin")]
        public string Uin{ get; set; }

        /// <summary>
        /// 场景名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SceneName")]
        public string SceneName{ get; set; }

        /// <summary>
        /// 触发规则
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SceneTrigger")]
        public string SceneTrigger{ get; set; }

        /// <summary>
        /// 录制时长 秒
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RecordDuration")]
        public long? RecordDuration{ get; set; }

        /// <summary>
        /// 存储时长 天
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StoreDuration")]
        public long? StoreDuration{ get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// 修改时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "IntId", this.IntId);
            this.SetParamSimple(map, prefix + "Uin", this.Uin);
            this.SetParamSimple(map, prefix + "SceneName", this.SceneName);
            this.SetParamSimple(map, prefix + "SceneTrigger", this.SceneTrigger);
            this.SetParamSimple(map, prefix + "RecordDuration", this.RecordDuration);
            this.SetParamSimple(map, prefix + "StoreDuration", this.StoreDuration);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
        }
    }
}

