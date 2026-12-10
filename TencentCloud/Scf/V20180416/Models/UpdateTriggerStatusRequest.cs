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

namespace TencentCloud.Scf.V20180416.Models
{
    using System.Collections.Generic;

    public class UpdateTriggerStatusRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 触发器的初始是能状态OPEN表示开启 CLOSE表示关闭
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Enable")]
        public string Enable{ get; set; }

        /// <summary>
        /// 函数名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FunctionName")]
        public string FunctionName{ get; set; }

        /// <summary>
        /// 触发器名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TriggerName")]
        public string TriggerName{ get; set; }

        /// <summary>
        /// 触发器类型，触发器类型，目前只支持 timer、 cos  、 ckafka三种类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// 触发器在创建时所指向的触发别名或版本，默认值为$LATEST
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Qualifier")]
        public string Qualifier{ get; set; }

        /// <summary>
        /// 函数所在的命名空间，默认值为default
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Namespace")]
        public string Namespace{ get; set; }

        /// <summary>
        /// 如果更新的触发器类型为 COS 触发器，该字段为必填值，存放 JSON 格式的数据 {"event":"cos:ObjectCreated:*"}，数据内容和 SetTrigger 接口中该字段的格式相同；如果更新的触发器类型为定时触发器或 CMQ 触发器，可以不指定该字段
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TriggerDesc")]
        public string TriggerDesc{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Enable", this.Enable);
            this.SetParamSimple(map, prefix + "FunctionName", this.FunctionName);
            this.SetParamSimple(map, prefix + "TriggerName", this.TriggerName);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "Qualifier", this.Qualifier);
            this.SetParamSimple(map, prefix + "Namespace", this.Namespace);
            this.SetParamSimple(map, prefix + "TriggerDesc", this.TriggerDesc);
        }
    }
}

