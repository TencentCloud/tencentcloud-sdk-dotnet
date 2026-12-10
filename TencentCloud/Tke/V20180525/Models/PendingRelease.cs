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

namespace TencentCloud.Tke.V20180525.Models
{
    using System.Collections.Generic;

    public class PendingRelease : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 应用状态详情
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Condition")]
        public string Condition{ get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatedTime")]
        public string CreatedTime{ get; set; }

        /// <summary>
        /// 应用ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ID")]
        public string ID{ get; set; }

        /// <summary>
        /// 应用名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 应用命名空间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Namespace")]
        public string Namespace{ get; set; }

        /// <summary>
        /// 应用状态，参考 Helm 发布状态。
        /// 可选值及其释义如下：
        /// • ​​unknown​​: 状态未知
        /// • ​​deployed​​: 已成功部署
        /// • ​​uninstalled​​: 已卸载
        /// • ​​superseded​​: 已被新版本替代
        /// • ​​failed​​: 部署失败
        /// • ​​uninstalling​​: 正在卸载中
        /// • ​​pending-install​​: 等待安装/安装进行中
        /// • ​​pending-upgrade​​: 等待升级/升级进行中
        /// • ​​pending-rollback​​: 等待回滚/回滚进行中
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdatedTime")]
        public string UpdatedTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Condition", this.Condition);
            this.SetParamSimple(map, prefix + "CreatedTime", this.CreatedTime);
            this.SetParamSimple(map, prefix + "ID", this.ID);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Namespace", this.Namespace);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "UpdatedTime", this.UpdatedTime);
        }
    }
}

