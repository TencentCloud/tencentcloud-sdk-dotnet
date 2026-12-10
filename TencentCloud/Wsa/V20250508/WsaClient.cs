/*
 * Copyright (c) 2018 Tencent. All Rights Reserved.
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

namespace TencentCloud.Wsa.V20250508
{

   using System.Threading.Tasks;
   using TencentCloud.Wsa.V20250508.Models;

   public class WsaClient : TencentCloud.Common.AbstractClient{

       private const string endpoint = "wsa.tencentcloudapi.com";
       private const string version = "2025-05-08";
       private const string sdkVersion = "SDK_NET_3.0.1551";

        /// <summary>
        /// Client constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        public WsaClient(TencentCloud.Common.Credential credential, string region)
            : this(credential, region, new TencentCloud.Common.Profile.ClientProfile { Language = TencentCloud.Common.Profile.Language.ZH_CN })
        {

        }

        /// <summary>
        /// Client Constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        /// <param name="profile">Client profiles.</param>
        public WsaClient(TencentCloud.Common.Credential credential, string region, TencentCloud.Common.Profile.ClientProfile profile)
            : base(endpoint, version, credential, region, profile)
        {
            SdkVersion = sdkVersion;
        }

        /// <summary>
        /// 元宝搜索（Tencent Yuanbao Search，wsa）以互联网全网公开资源为基础，叠加腾讯优质内容生态，结合元宝 App 联网搜索应用实践，从数据收录到智能检索召回，全链路构建 AI 友好搜索引擎。合作伙伴通过检索词发起请求，接口以 JSON 形式返回搜索结果对应的排序信息、数据字段，合作伙伴可在业务场景中结合搜索结果的内容，扩充信息内容源，丰富展现效果，提升用户的查询满意度。
        /// </summary>
        /// <param name="req"><see cref="SearchProRequest"/></param>
        /// <returns><see cref="SearchProResponse"/></returns>
        public Task<SearchProResponse> SearchPro(SearchProRequest req)
        {
            return InternalRequestAsync<SearchProResponse>(req, "SearchPro");
        }

        /// <summary>
        /// 元宝搜索（Tencent Yuanbao Search，wsa）以互联网全网公开资源为基础，叠加腾讯优质内容生态，结合元宝 App 联网搜索应用实践，从数据收录到智能检索召回，全链路构建 AI 友好搜索引擎。合作伙伴通过检索词发起请求，接口以 JSON 形式返回搜索结果对应的排序信息、数据字段，合作伙伴可在业务场景中结合搜索结果的内容，扩充信息内容源，丰富展现效果，提升用户的查询满意度。
        /// </summary>
        /// <param name="req"><see cref="SearchProRequest"/></param>
        /// <returns><see cref="SearchProResponse"/></returns>
        public SearchProResponse SearchProSync(SearchProRequest req)
        {
            return InternalRequestAsync<SearchProResponse>(req, "SearchPro")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

    }
}
