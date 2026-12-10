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

namespace TencentCloud.Cloudstudio.V20230508.Models
{
    using System.Collections.Generic;

    public class ModifyWorkspaceRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>工作空间 SpaceKey. 更新该工作空间的属性</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpaceKey")]
        public string SpaceKey{ get; set; }

        /// <summary>
        /// <p>工作空间名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>工作空间描述</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>工作空间规格。STANDARD: 2C4G, CALCULATION: 4C8G, PROFESSION: 8C16G. 默认是 STANDARD。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Specs")]
        public string Specs{ get; set; }

        /// <summary>
        /// <p>环境变量. 会被注入到工作空间中</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Envs")]
        public Env[] Envs{ get; set; }

        /// <summary>
        /// <p>预装插件. 工作空间启动时, 会自动安装这些插件</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Extensions")]
        public string[] Extensions{ get; set; }

        /// <summary>
        /// <p>工作空间生命周期钩子.  分为三个阶段 init, start, destroy. 分别表示工作空间数据初始化阶段, 工作空间启动阶段, 工作空间关闭阶段.  用户可以自定义 shell 命令.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Lifecycle")]
        public LifeCycle Lifecycle{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SpaceKey", this.SpaceKey);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "Specs", this.Specs);
            this.SetParamArrayObj(map, prefix + "Envs.", this.Envs);
            this.SetParamArraySimple(map, prefix + "Extensions.", this.Extensions);
            this.SetParamObj(map, prefix + "Lifecycle.", this.Lifecycle);
        }
    }
}

