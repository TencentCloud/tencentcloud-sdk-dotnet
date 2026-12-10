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

namespace TencentCloud.Monitor.V20230616.Models
{
    using System.Collections.Generic;

    public class FeiShuRobotNoticeTmpl : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>内容模板</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ContentTmpl")]
        public string ContentTmpl{ get; set; }

        /// <summary>
        /// <p>标题模板</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TitleTmpl")]
        public string TitleTmpl{ get; set; }

        /// <summary>
        /// <p>通知内容模版标题自定义颜色</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TitleColor")]
        public RobotNoticeTitleColor TitleColor{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ContentTmpl", this.ContentTmpl);
            this.SetParamSimple(map, prefix + "TitleTmpl", this.TitleTmpl);
            this.SetParamObj(map, prefix + "TitleColor.", this.TitleColor);
        }
    }
}

